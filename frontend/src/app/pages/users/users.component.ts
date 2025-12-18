import { Component, inject, OnInit, signal } from '@angular/core';
import { CommonModule, DatePipe } from '@angular/common';
import { FormBuilder, FormGroup, ReactiveFormsModule, Validators } from '@angular/forms';
import { TableModule } from 'primeng/table';
import { ButtonModule } from 'primeng/button';
import { DialogModule } from 'primeng/dialog';
import { InputTextModule } from 'primeng/inputtext';
import { DropdownModule } from 'primeng/dropdown';
import { PasswordModule } from 'primeng/password';
import { TagModule } from 'primeng/tag';
import { TooltipModule } from 'primeng/tooltip';
import { MessageService } from 'primeng/api';
import { LayoutComponent } from '../../components/layout/layout.component';
import { UserService } from '../../services/user.service';
import { AuthService } from '../../services/auth.service';
import { User, UpdateUserDto, CreateUserDto } from '../../models/user.model';

@Component({
  selector: 'app-users',
  standalone: true,
  imports: [
    CommonModule,
    ReactiveFormsModule,
    TableModule,
    ButtonModule,
    DialogModule,
    InputTextModule,
    DropdownModule,
    PasswordModule,
    TagModule,
    TooltipModule,
    LayoutComponent,
    DatePipe
  ],
  template: `
    <app-layout>
      <div class="users-page">
        <div class="page-header">
          <div class="header-content">
            <h1><i class="pi pi-users"></i> User Management</h1>
            <p class="subtitle">Manage system users and their roles</p>
          </div>
          <button class="btn-primary" (click)="openCreateDialog()">
            <i class="pi pi-user-plus"></i> Add User
          </button>
        </div>

        <div class="stats-bar">
          <div class="stat-item">
            <span class="stat-value">{{ users().length }}</span>
            <span class="stat-label">Total Users</span>
          </div>
          <div class="stat-item">
            <span class="stat-value">{{ getAdminCount() }}</span>
            <span class="stat-label">Admins</span>
          </div>
          <div class="stat-item">
            <span class="stat-value">{{ getUserCount() }}</span>
            <span class="stat-label">Regular Users</span>
          </div>
        </div>

        <div class="table-container">
          <p-table 
            [value]="users()"
            [paginator]="true"
            [rows]="10"
            [loading]="loading()"
            [globalFilterFields]="['username', 'email', 'role']"
            styleClass="p-datatable-striped"
          >
            <ng-template pTemplate="caption">
              <div class="table-header">
                <input 
                  type="text" 
                  pInputText 
                  placeholder="Search users..."
                  (input)="onSearch($event)"
                  class="search-input"
                />
              </div>
            </ng-template>

            <ng-template pTemplate="header">
              <tr>
                <th pSortableColumn="username">Username <p-sortIcon field="username"></p-sortIcon></th>
                <th pSortableColumn="email">Email <p-sortIcon field="email"></p-sortIcon></th>
                <th pSortableColumn="role">Role <p-sortIcon field="role"></p-sortIcon></th>
                <th pSortableColumn="createdAt">Created <p-sortIcon field="createdAt"></p-sortIcon></th>
                <th>Actions</th>
              </tr>
            </ng-template>

            <ng-template pTemplate="body" let-user>
              <tr>
                <td>
                  <div class="user-info">
                    <div class="avatar" [class.admin]="user.role === 'Admin'">
                      {{ user.username.charAt(0).toUpperCase() }}
                    </div>
                    <span>{{ user.username }}</span>
                  </div>
                </td>
                <td>{{ user.email }}</td>
                <td>
                  <p-tag 
                    [value]="user.role" 
                    [severity]="user.role === 'Admin' ? 'danger' : 'info'"
                  ></p-tag>
                </td>
                <td>{{ user.createdAt | date:'medium' }}</td>
                <td>
                  <div class="action-buttons">
                    <button 
                      pButton 
                      icon="pi pi-pencil"
                      class="p-button-rounded p-button-text p-button-sm"
                      pTooltip="Edit User"
                      (click)="openEditDialog(user)"
                    ></button>
                    <button 
                      pButton 
                      icon="pi pi-trash"
                      class="p-button-rounded p-button-text p-button-danger p-button-sm"
                      pTooltip="Delete User"
                      (click)="confirmDelete(user)"
                      [disabled]="user.id === currentUserId"
                    ></button>
                  </div>
                </td>
              </tr>
            </ng-template>

            <ng-template pTemplate="emptymessage">
              <tr>
                <td colspan="5" class="empty-message">
                  <i class="pi pi-users"></i>
                  <p>No users found</p>
                </td>
              </tr>
            </ng-template>
          </p-table>
        </div>

        <!-- Create/Edit Dialog -->
        <p-dialog
          [(visible)]="dialogVisible"
          [header]="editMode ? 'Edit User' : 'Create New User'"
          [modal]="true"
          [style]="{width: '500px'}"
          [draggable]="false"
          [resizable]="false"
        >
          <form [formGroup]="userForm" class="user-form">
            <div class="form-field">
              <label for="username">
                <i class="pi pi-user"></i> Username <span class="required">*</span>
              </label>
              <input 
                id="username"
                type="text" 
                pInputText 
                formControlName="username"
                placeholder="Enter username"
                [class.ng-invalid]="isFieldInvalid('username')"
              />
              <small class="error-message" *ngIf="isFieldInvalid('username')">
                <span *ngIf="userForm.get('username')?.errors?.['required']">Username is required</span>
                <span *ngIf="userForm.get('username')?.errors?.['minlength']">Minimum 3 characters</span>
                <span *ngIf="userForm.get('username')?.errors?.['maxlength']">Maximum 50 characters</span>
              </small>
            </div>

            <div class="form-field">
              <label for="email">
                <i class="pi pi-envelope"></i> Email <span class="required">*</span>
              </label>
              <input 
                id="email"
                type="email" 
                pInputText 
                formControlName="email"
                placeholder="Enter email address"
                [class.ng-invalid]="isFieldInvalid('email')"
              />
              <small class="error-message" *ngIf="isFieldInvalid('email')">
                <span *ngIf="userForm.get('email')?.errors?.['required']">Email is required</span>
                <span *ngIf="userForm.get('email')?.errors?.['email']">Please enter a valid email</span>
              </small>
            </div>

            <div class="form-field" *ngIf="!editMode">
              <label for="password">
                <i class="pi pi-lock"></i> Password <span class="required">*</span>
              </label>
              <p-password 
                id="password"
                formControlName="password"
                [toggleMask]="true"
                [feedback]="true"
                placeholder="Enter password"
                styleClass="w-full"
                inputStyleClass="w-full"
              ></p-password>
              <small class="error-message" *ngIf="isFieldInvalid('password')">
                <span *ngIf="userForm.get('password')?.errors?.['required']">Password is required</span>
                <span *ngIf="userForm.get('password')?.errors?.['minlength']">Minimum 6 characters</span>
                <span *ngIf="userForm.get('password')?.errors?.['pattern']">Must contain uppercase, lowercase, and number</span>
              </small>
            </div>

            <div class="form-field">
              <label for="role">
                <i class="pi pi-shield"></i> Role <span class="required">*</span>
              </label>
              <p-dropdown
                id="role"
                formControlName="role"
                [options]="roles"
                optionLabel="label"
                optionValue="value"
                placeholder="Select role"
                styleClass="w-full"
              ></p-dropdown>
              <small class="error-message" *ngIf="isFieldInvalid('role')">
                Role is required
              </small>
            </div>
          </form>

          <ng-template pTemplate="footer">
            <button class="btn-secondary" (click)="closeDialog()">Cancel</button>
            <button 
              class="btn-primary" 
              (click)="saveUser()"
              [disabled]="userForm.invalid || saving()"
            >
              <i class="pi pi-spinner pi-spin" *ngIf="saving()"></i>
              {{ editMode ? 'Update User' : 'Create User' }}
            </button>
          </ng-template>
        </p-dialog>

        <!-- Delete Confirmation Dialog -->
        <p-dialog
          [(visible)]="deleteDialogVisible"
          header="Confirm Delete"
          [modal]="true"
          [style]="{width: '400px'}"
          [draggable]="false"
        >
          <div class="delete-confirm">
            <i class="pi pi-exclamation-triangle warning-icon"></i>
            <p>Are you sure you want to delete user <strong>{{ userToDelete?.username }}</strong>?</p>
            <p class="warning-text">This action cannot be undone.</p>
          </div>

          <ng-template pTemplate="footer">
            <button class="btn-secondary" (click)="deleteDialogVisible = false">Cancel</button>
            <button class="btn-danger" (click)="deleteUser()">
              <i class="pi pi-trash"></i> Delete User
            </button>
          </ng-template>
        </p-dialog>
      </div>
    </app-layout>
  `,
  styles: [`
    .users-page {
      padding: 24px;
      max-width: 1400px;
      margin: 0 auto;
    }

    .page-header {
      display: flex;
      justify-content: space-between;
      align-items: flex-start;
      margin-bottom: 24px;
    }

    .header-content h1 {
      margin: 0;
      font-size: 28px;
      color: #1e293b;
      display: flex;
      align-items: center;
      gap: 12px;
    }

    .header-content h1 i {
      color: #6366f1;
    }

    .subtitle {
      margin: 8px 0 0;
      color: #64748b;
    }

    .stats-bar {
      display: flex;
      gap: 24px;
      margin-bottom: 24px;
    }

    .stat-item {
      background: linear-gradient(135deg, #6366f1, #8b5cf6);
      padding: 20px 32px;
      border-radius: 12px;
      color: white;
      min-width: 150px;
    }

    .stat-value {
      display: block;
      font-size: 32px;
      font-weight: 700;
    }

    .stat-label {
      font-size: 14px;
      opacity: 0.9;
    }

    .table-container {
      background: white;
      border-radius: 12px;
      box-shadow: 0 4px 6px -1px rgba(0, 0, 0, 0.1);
      overflow: hidden;
    }

    .table-header {
      padding: 16px;
      border-bottom: 1px solid #e2e8f0;
    }

    .search-input {
      width: 100%;
      max-width: 300px;
      padding: 10px 16px;
      border: 1px solid #e2e8f0;
      border-radius: 8px;
      font-size: 14px;
    }

    .user-info {
      display: flex;
      align-items: center;
      gap: 12px;
    }

    .avatar {
      width: 36px;
      height: 36px;
      border-radius: 50%;
      background: #e0e7ff;
      color: #6366f1;
      display: flex;
      align-items: center;
      justify-content: center;
      font-weight: 600;
      font-size: 14px;
    }

    .avatar.admin {
      background: #fee2e2;
      color: #dc2626;
    }

    .action-buttons {
      display: flex;
      gap: 4px;
    }

    .empty-message {
      text-align: center;
      padding: 48px;
      color: #94a3b8;
    }

    .empty-message i {
      font-size: 48px;
      margin-bottom: 16px;
    }

    /* Buttons */
    .btn-primary {
      background: linear-gradient(135deg, #6366f1, #8b5cf6);
      color: white;
      border: none;
      padding: 12px 24px;
      border-radius: 8px;
      font-weight: 600;
      cursor: pointer;
      display: flex;
      align-items: center;
      gap: 8px;
      transition: transform 0.2s, box-shadow 0.2s;
    }

    .btn-primary:hover:not(:disabled) {
      transform: translateY(-2px);
      box-shadow: 0 4px 12px rgba(99, 102, 241, 0.4);
    }

    .btn-primary:disabled {
      opacity: 0.6;
      cursor: not-allowed;
    }

    .btn-secondary {
      background: #f1f5f9;
      color: #475569;
      border: none;
      padding: 12px 24px;
      border-radius: 8px;
      font-weight: 600;
      cursor: pointer;
    }

    .btn-secondary:hover {
      background: #e2e8f0;
    }

    .btn-danger {
      background: #ef4444;
      color: white;
      border: none;
      padding: 12px 24px;
      border-radius: 8px;
      font-weight: 600;
      cursor: pointer;
      display: flex;
      align-items: center;
      gap: 8px;
    }

    .btn-danger:hover {
      background: #dc2626;
    }

    /* Form Styles */
    .user-form {
      display: flex;
      flex-direction: column;
      gap: 20px;
    }

    .form-field {
      display: flex;
      flex-direction: column;
      gap: 8px;
    }

    .form-field label {
      font-weight: 600;
      color: #374151;
      display: flex;
      align-items: center;
      gap: 8px;
      font-size: 14px;
    }

    .form-field label i {
      color: #6366f1;
    }

    .required {
      color: #ef4444;
    }

    .error-message {
      color: #ef4444;
      font-size: 12px;
    }

    .w-full {
      width: 100%;
    }

    /* Delete Dialog */
    .delete-confirm {
      text-align: center;
      padding: 16px 0;
    }

    .warning-icon {
      font-size: 48px;
      color: #f59e0b;
      margin-bottom: 16px;
    }

    .warning-text {
      color: #64748b;
      font-size: 14px;
    }

    :host ::ng-deep {
      .p-datatable .p-datatable-thead > tr > th {
        background: #f8fafc;
        color: #475569;
        font-weight: 600;
        padding: 16px;
        border-bottom: 2px solid #e2e8f0;
      }

      .p-datatable .p-datatable-tbody > tr > td {
        padding: 16px;
        border-bottom: 1px solid #f1f5f9;
      }

      .p-datatable .p-datatable-tbody > tr:hover {
        background: #f8fafc;
      }

      .p-inputtext {
        width: 100%;
        padding: 12px 16px;
        border: 1px solid #e2e8f0;
        border-radius: 8px;
      }

      .p-inputtext:enabled:focus {
        border-color: #6366f1;
        box-shadow: 0 0 0 3px rgba(99, 102, 241, 0.1);
      }

      .p-inputtext.ng-invalid.ng-touched {
        border-color: #ef4444;
      }

      .p-dropdown {
        width: 100%;
        border-radius: 8px;
      }

      .p-password {
        width: 100%;
      }

      .p-dialog .p-dialog-footer {
        display: flex;
        gap: 12px;
        justify-content: flex-end;
        padding: 16px 24px;
        border-top: 1px solid #e2e8f0;
      }
    }
  `]
})
export class UsersComponent implements OnInit {
  private userService = inject(UserService);
  private authService = inject(AuthService);
  private messageService = inject(MessageService);
  private fb = inject(FormBuilder);

  users = signal<User[]>([]);
  loading = signal(false);
  saving = signal(false);
  
  dialogVisible = false;
  deleteDialogVisible = false;
  editMode = false;
  
  selectedUser: User | null = null;
  userToDelete: User | null = null;
  currentUserId = this.authService.currentUser()?.sub || '';

  roles = [
    { label: 'Admin', value: 'Admin' },
    { label: 'User', value: 'User' }
  ];

  userForm: FormGroup = this.fb.group({
    username: ['', [Validators.required, Validators.minLength(3), Validators.maxLength(50)]],
    email: ['', [Validators.required, Validators.email]],
    password: ['', [Validators.required, Validators.minLength(6), Validators.pattern(/^(?=.*[a-z])(?=.*[A-Z])(?=.*\d).+$/)]],
    role: ['User', Validators.required]
  });

  ngOnInit(): void {
    this.loadUsers();
  }

  loadUsers(): void {
    this.loading.set(true);
    this.userService.getAll().subscribe({
      next: (data) => {
        this.users.set(data);
        this.loading.set(false);
      },
      error: (err) => {
        this.loading.set(false);
        this.messageService.add({
          severity: 'error',
          summary: 'Error',
          detail: 'Failed to load users'
        });
      }
    });
  }

  getAdminCount(): number {
    return this.users().filter(u => u.role === 'Admin').length;
  }

  getUserCount(): number {
    return this.users().filter(u => u.role === 'User').length;
  }

  onSearch(event: Event): void {
    // Table filtering handled by PrimeNG
  }

  isFieldInvalid(fieldName: string): boolean {
    const field = this.userForm.get(fieldName);
    return !!(field && field.invalid && (field.dirty || field.touched));
  }

  openCreateDialog(): void {
    this.editMode = false;
    this.selectedUser = null;
    this.userForm.reset({ role: 'User' });
    this.userForm.get('password')?.setValidators([
      Validators.required, 
      Validators.minLength(6),
      Validators.pattern(/^(?=.*[a-z])(?=.*[A-Z])(?=.*\d).+$/)
    ]);
    this.userForm.get('password')?.updateValueAndValidity();
    this.dialogVisible = true;
  }

  openEditDialog(user: User): void {
    this.editMode = true;
    this.selectedUser = user;
    this.userForm.patchValue({
      username: user.username,
      email: user.email,
      role: user.role
    });
    // Password not required for edit
    this.userForm.get('password')?.clearValidators();
    this.userForm.get('password')?.updateValueAndValidity();
    this.dialogVisible = true;
  }

  closeDialog(): void {
    this.dialogVisible = false;
    this.userForm.reset();
    this.selectedUser = null;
  }

  saveUser(): void {
    if (this.userForm.invalid) return;

    this.saving.set(true);
    const formValue = this.userForm.value;

    if (this.editMode && this.selectedUser) {
      const updateDto: UpdateUserDto = {
        username: formValue.username,
        email: formValue.email,
        role: formValue.role
      };

      this.userService.update(this.selectedUser.id, updateDto).subscribe({
        next: () => {
          this.messageService.add({
            severity: 'success',
            summary: 'Success',
            detail: 'User updated successfully'
          });
          this.loadUsers();
          this.closeDialog();
          this.saving.set(false);
        },
        error: (err) => {
          this.saving.set(false);
          this.messageService.add({
            severity: 'error',
            summary: 'Error',
            detail: err.error?.error || 'Failed to update user'
          });
        }
      });
    } else {
      const createDto: CreateUserDto = {
        username: formValue.username,
        email: formValue.email,
        password: formValue.password,
        role: formValue.role
      };

      this.userService.createAdmin(createDto).subscribe({
        next: () => {
          this.messageService.add({
            severity: 'success',
            summary: 'Success',
            detail: 'User created successfully'
          });
          this.loadUsers();
          this.closeDialog();
          this.saving.set(false);
        },
        error: (err) => {
          this.saving.set(false);
          this.messageService.add({
            severity: 'error',
            summary: 'Error',
            detail: err.error?.error || 'Failed to create user'
          });
        }
      });
    }
  }

  confirmDelete(user: User): void {
    this.userToDelete = user;
    this.deleteDialogVisible = true;
  }

  deleteUser(): void {
    if (!this.userToDelete) return;

    this.userService.delete(this.userToDelete.id).subscribe({
      next: () => {
        this.messageService.add({
          severity: 'success',
          summary: 'Success',
          detail: 'User deleted successfully'
        });
        this.loadUsers();
        this.deleteDialogVisible = false;
        this.userToDelete = null;
      },
      error: (err) => {
        this.messageService.add({
          severity: 'error',
          summary: 'Error',
          detail: err.error?.error || 'Failed to delete user'
        });
      }
    });
  }
}

