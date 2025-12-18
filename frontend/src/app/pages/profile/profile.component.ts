import { Component, inject, OnInit, signal } from '@angular/core';
import { CommonModule, DatePipe } from '@angular/common';
import { FormBuilder, FormGroup, ReactiveFormsModule, Validators } from '@angular/forms';
import { InputTextModule } from 'primeng/inputtext';
import { ButtonModule } from 'primeng/button';
import { CardModule } from 'primeng/card';
import { TagModule } from 'primeng/tag';
import { MessageService } from 'primeng/api';
import { LayoutComponent } from '../../components/layout/layout.component';
import { UserService } from '../../services/user.service';
import { AuthService } from '../../services/auth.service';
import { User, UpdateUserDto } from '../../models/user.model';

@Component({
  selector: 'app-profile',
  standalone: true,
  imports: [
    CommonModule,
    ReactiveFormsModule,
    InputTextModule,
    ButtonModule,
    CardModule,
    TagModule,
    LayoutComponent,
    DatePipe
  ],
  template: `
    <app-layout>
      <div class="profile-page">
        <div class="profile-header">
          <div class="avatar-large" [class.admin]="isAdmin()">
            {{ getInitial() }}
          </div>
          <div class="profile-info">
            <h1>{{ user()?.username || 'Loading...' }}</h1>
            <p-tag 
              [value]="user()?.role || ''" 
              [severity]="isAdmin() ? 'danger' : 'info'"
            ></p-tag>
          </div>
        </div>

        <div class="profile-content">
          <div class="profile-card">
            <div class="card-header">
              <h2><i class="pi pi-user"></i> Profile Information</h2>
              <button 
                *ngIf="!editMode"
                class="btn-edit" 
                (click)="enableEdit()"
              >
                <i class="pi pi-pencil"></i> Edit Profile
              </button>
            </div>

            <form [formGroup]="profileForm" *ngIf="editMode" class="profile-form">
              <div class="form-row">
                <div class="form-field">
                  <label for="username">
                    <i class="pi pi-user"></i> Username <span class="required">*</span>
                  </label>
                  <input 
                    id="username"
                    type="text" 
                    pInputText 
                    formControlName="username"
                    [class.ng-invalid]="isFieldInvalid('username')"
                  />
                  <small class="error-message" *ngIf="isFieldInvalid('username')">
                    <span *ngIf="profileForm.get('username')?.errors?.['required']">Username is required</span>
                    <span *ngIf="profileForm.get('username')?.errors?.['minlength']">Minimum 3 characters</span>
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
                    [class.ng-invalid]="isFieldInvalid('email')"
                  />
                  <small class="error-message" *ngIf="isFieldInvalid('email')">
                    <span *ngIf="profileForm.get('email')?.errors?.['required']">Email is required</span>
                    <span *ngIf="profileForm.get('email')?.errors?.['email']">Please enter a valid email</span>
                  </small>
                </div>
              </div>

              <div class="form-actions">
                <button class="btn-secondary" type="button" (click)="cancelEdit()">Cancel</button>
                <button 
                  class="btn-primary" 
                  type="submit"
                  (click)="saveProfile()"
                  [disabled]="profileForm.invalid || saving()"
                >
                  <i class="pi pi-spinner pi-spin" *ngIf="saving()"></i>
                  <i class="pi pi-check" *ngIf="!saving()"></i>
                  Save Changes
                </button>
              </div>
            </form>

            <div class="profile-details" *ngIf="!editMode">
              <div class="detail-item">
                <span class="label"><i class="pi pi-user"></i> Username</span>
                <span class="value">{{ user()?.username }}</span>
              </div>
              <div class="detail-item">
                <span class="label"><i class="pi pi-envelope"></i> Email</span>
                <span class="value">{{ user()?.email }}</span>
              </div>
              <div class="detail-item">
                <span class="label"><i class="pi pi-shield"></i> Role</span>
                <span class="value">{{ user()?.role }}</span>
              </div>
              <div class="detail-item">
                <span class="label"><i class="pi pi-calendar"></i> Member Since</span>
                <span class="value">{{ user()?.createdAt | date:'longDate' }}</span>
              </div>
            </div>
          </div>

          <div class="profile-card permissions-card">
            <div class="card-header">
              <h2><i class="pi pi-lock"></i> Permissions</h2>
            </div>
            <div class="permissions-list">
              <div class="permission-item">
                <i class="pi pi-check-circle" [class.granted]="true"></i>
                <span>View Products</span>
              </div>
              <div class="permission-item">
                <i class="pi" [class.pi-check-circle]="isAdmin()" [class.pi-times-circle]="!isAdmin()" [class.granted]="isAdmin()"></i>
                <span>Create Products</span>
              </div>
              <div class="permission-item">
                <i class="pi" [class.pi-check-circle]="isAdmin()" [class.pi-times-circle]="!isAdmin()" [class.granted]="isAdmin()"></i>
                <span>Edit Products</span>
              </div>
              <div class="permission-item">
                <i class="pi" [class.pi-check-circle]="isAdmin()" [class.pi-times-circle]="!isAdmin()" [class.granted]="isAdmin()"></i>
                <span>Delete Products</span>
              </div>
              <div class="permission-item">
                <i class="pi" [class.pi-check-circle]="isAdmin()" [class.pi-times-circle]="!isAdmin()" [class.granted]="isAdmin()"></i>
                <span>Manage Users</span>
              </div>
            </div>
          </div>
        </div>
      </div>
    </app-layout>
  `,
  styles: [`
    .profile-page {
      padding: 24px;
      max-width: 1000px;
      margin: 0 auto;
    }

    .profile-header {
      display: flex;
      align-items: center;
      gap: 24px;
      margin-bottom: 32px;
      padding: 32px;
      background: linear-gradient(135deg, #6366f1, #8b5cf6);
      border-radius: 16px;
      color: white;
    }

    .avatar-large {
      width: 100px;
      height: 100px;
      border-radius: 50%;
      background: rgba(255, 255, 255, 0.2);
      display: flex;
      align-items: center;
      justify-content: center;
      font-size: 42px;
      font-weight: 700;
      border: 4px solid rgba(255, 255, 255, 0.3);
    }

    .avatar-large.admin {
      border-color: #fbbf24;
    }

    .profile-info h1 {
      margin: 0 0 8px;
      font-size: 32px;
    }

    .profile-content {
      display: grid;
      gap: 24px;
    }

    .profile-card {
      background: white;
      border-radius: 12px;
      box-shadow: 0 4px 6px -1px rgba(0, 0, 0, 0.1);
      overflow: hidden;
    }

    .card-header {
      display: flex;
      justify-content: space-between;
      align-items: center;
      padding: 20px 24px;
      border-bottom: 1px solid #e2e8f0;
    }

    .card-header h2 {
      margin: 0;
      font-size: 18px;
      color: #1e293b;
      display: flex;
      align-items: center;
      gap: 10px;
    }

    .card-header h2 i {
      color: #6366f1;
    }

    .btn-edit {
      background: transparent;
      border: 1px solid #6366f1;
      color: #6366f1;
      padding: 8px 16px;
      border-radius: 8px;
      cursor: pointer;
      display: flex;
      align-items: center;
      gap: 8px;
      font-weight: 500;
      transition: all 0.2s;
    }

    .btn-edit:hover {
      background: #6366f1;
      color: white;
    }

    .profile-details {
      padding: 24px;
      display: grid;
      grid-template-columns: repeat(2, 1fr);
      gap: 24px;
    }

    .detail-item {
      display: flex;
      flex-direction: column;
      gap: 8px;
    }

    .detail-item .label {
      color: #64748b;
      font-size: 14px;
      display: flex;
      align-items: center;
      gap: 8px;
    }

    .detail-item .label i {
      color: #6366f1;
    }

    .detail-item .value {
      font-size: 16px;
      color: #1e293b;
      font-weight: 500;
    }

    /* Form Styles */
    .profile-form {
      padding: 24px;
    }

    .form-row {
      display: grid;
      grid-template-columns: repeat(2, 1fr);
      gap: 24px;
      margin-bottom: 24px;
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

    .form-actions {
      display: flex;
      justify-content: flex-end;
      gap: 12px;
      padding-top: 16px;
      border-top: 1px solid #e2e8f0;
    }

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

    /* Permissions */
    .permissions-card .card-header {
      background: #f8fafc;
    }

    .permissions-list {
      padding: 24px;
      display: grid;
      grid-template-columns: repeat(2, 1fr);
      gap: 16px;
    }

    .permission-item {
      display: flex;
      align-items: center;
      gap: 12px;
      padding: 12px;
      background: #f8fafc;
      border-radius: 8px;
    }

    .permission-item i {
      font-size: 20px;
      color: #94a3b8;
    }

    .permission-item i.granted {
      color: #22c55e;
    }

    .permission-item i.pi-times-circle {
      color: #ef4444;
    }

    :host ::ng-deep {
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
    }

    @media (max-width: 768px) {
      .profile-details,
      .form-row,
      .permissions-list {
        grid-template-columns: 1fr;
      }

      .profile-header {
        flex-direction: column;
        text-align: center;
      }
    }
  `]
})
export class ProfileComponent implements OnInit {
  private userService = inject(UserService);
  private authService = inject(AuthService);
  private messageService = inject(MessageService);
  private fb = inject(FormBuilder);

  user = signal<User | null>(null);
  saving = signal(false);
  editMode = false;

  profileForm: FormGroup = this.fb.group({
    username: ['', [Validators.required, Validators.minLength(3)]],
    email: ['', [Validators.required, Validators.email]]
  });

  ngOnInit(): void {
    this.loadProfile();
  }

  loadProfile(): void {
    const userId = this.authService.currentUser()?.sub;
    if (userId) {
      this.userService.getById(userId).subscribe({
        next: (data) => {
          this.user.set(data);
          this.profileForm.patchValue({
            username: data.username,
            email: data.email
          });
        },
        error: () => {
          this.messageService.add({
            severity: 'error',
            summary: 'Error',
            detail: 'Failed to load profile'
          });
        }
      });
    }
  }

  isAdmin(): boolean {
    return this.authService.isAdmin();
  }

  getInitial(): string {
    return this.user()?.username?.charAt(0).toUpperCase() || '?';
  }

  isFieldInvalid(fieldName: string): boolean {
    const field = this.profileForm.get(fieldName);
    return !!(field && field.invalid && (field.dirty || field.touched));
  }

  enableEdit(): void {
    this.editMode = true;
  }

  cancelEdit(): void {
    this.editMode = false;
    if (this.user()) {
      this.profileForm.patchValue({
        username: this.user()!.username,
        email: this.user()!.email
      });
    }
  }

  saveProfile(): void {
    if (this.profileForm.invalid) return;

    const userId = this.authService.currentUser()?.sub;
    if (!userId) return;

    this.saving.set(true);
    const updateDto: UpdateUserDto = {
      username: this.profileForm.value.username,
      email: this.profileForm.value.email,
      role: null // Users cannot change their own role
    };

    this.userService.update(userId, updateDto).subscribe({
      next: () => {
        this.messageService.add({
          severity: 'success',
          summary: 'Success',
          detail: 'Profile updated successfully'
        });
        this.loadProfile();
        this.editMode = false;
        this.saving.set(false);
      },
      error: (err) => {
        this.saving.set(false);
        this.messageService.add({
          severity: 'error',
          summary: 'Error',
          detail: err.error?.error || 'Failed to update profile'
        });
      }
    });
  }
}

