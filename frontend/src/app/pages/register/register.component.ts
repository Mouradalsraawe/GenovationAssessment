import { Component, inject } from '@angular/core';
import { CommonModule } from '@angular/common';
import { FormsModule } from '@angular/forms';
import { Router, RouterLink } from '@angular/router';
import { InputTextModule } from 'primeng/inputtext';
import { ButtonModule } from 'primeng/button';
import { PasswordModule } from 'primeng/password';
import { DropdownModule } from 'primeng/dropdown';
import { MessageService } from 'primeng/api';
import { ToastModule } from 'primeng/toast';
import { AuthService } from '../../services/auth.service';

@Component({
  selector: 'app-register',
  standalone: true,
  imports: [
    CommonModule,
    FormsModule,
    RouterLink,
    InputTextModule,
    ButtonModule,
    PasswordModule,
    DropdownModule,
    ToastModule
  ],
  providers: [MessageService],
  template: `
    <p-toast></p-toast>
    <div class="register-container">
      <div class="register-background">
        <div class="gradient-orb orb-1"></div>
        <div class="gradient-orb orb-2"></div>
        <div class="grid-pattern"></div>
      </div>
      
      <div class="register-card animate-fade-in">
        <div class="register-header">
          <div class="logo">
            <i class="pi pi-user-plus"></i>
          </div>
          <h1 class="gradient-text">Create Account</h1>
          <p class="subtitle">Join us and start managing products</p>
        </div>
        
        <form (ngSubmit)="onRegister()" class="register-form">
          <div class="form-group">
            <label class="form-label-custom" for="username">
              <i class="pi pi-user"></i> Username
            </label>
            <input
              type="text"
              pInputText
              id="username"
              [(ngModel)]="username"
              name="username"
              class="w-100"
              placeholder="Choose a username"
              [disabled]="loading"
            />
          </div>
          
          <div class="form-group">
            <label class="form-label-custom" for="email">
              <i class="pi pi-envelope"></i> Email
            </label>
            <input
              type="email"
              pInputText
              id="email"
              [(ngModel)]="email"
              name="email"
              class="w-100"
              placeholder="Enter your email"
              [disabled]="loading"
            />
          </div>
          
          <div class="form-group">
            <label class="form-label-custom" for="password">
              <i class="pi pi-lock"></i> Password
            </label>
            <p-password
              id="password"
              [(ngModel)]="password"
              name="password"
              [feedback]="true"
              [toggleMask]="true"
              styleClass="w-100"
              inputStyleClass="w-100"
              placeholder="Create a strong password"
              [disabled]="loading"
            ></p-password>
          </div>
          
          <div class="form-group">
            <label class="form-label-custom" for="role">
              <i class="pi pi-shield"></i> Role
            </label>
            <p-dropdown
              id="role"
              [(ngModel)]="role"
              name="role"
              [options]="roles"
              optionLabel="label"
              optionValue="value"
              placeholder="Select a role"
              styleClass="w-100"
              [disabled]="loading"
            ></p-dropdown>
          </div>
          
          <button
            type="submit"
            class="btn-primary-custom w-100 mt-4"
            [disabled]="loading || !isValid()"
          >
            <span *ngIf="!loading">
              <i class="pi pi-user-plus me-2"></i> Create Account
            </span>
            <span *ngIf="loading">
              <i class="pi pi-spinner pi-spin me-2"></i> Creating...
            </span>
          </button>
        </form>
        
        <div class="register-footer">
          <p>Already have an account? 
            <a routerLink="/login" class="link-primary">Sign in</a>
          </p>
        </div>
      </div>
    </div>
  `,
  styles: [`
    .register-container {
      min-height: 100vh;
      display: flex;
      align-items: center;
      justify-content: center;
      padding: 2rem;
      position: relative;
      overflow: hidden;
    }
    
    .register-background {
      position: absolute;
      inset: 0;
      pointer-events: none;
    }
    
    .gradient-orb {
      position: absolute;
      border-radius: 50%;
      filter: blur(80px);
      opacity: 0.4;
    }
    
    .orb-1 {
      width: 400px;
      height: 400px;
      background: linear-gradient(135deg, #6366f1, #8b5cf6);
      top: -100px;
      right: -100px;
    }
    
    .orb-2 {
      width: 300px;
      height: 300px;
      background: linear-gradient(135deg, #14b8a6, #0891b2);
      bottom: -50px;
      left: -50px;
    }
    
    .grid-pattern {
      position: absolute;
      inset: 0;
      background-image: 
        linear-gradient(rgba(51, 65, 85, 0.1) 1px, transparent 1px),
        linear-gradient(90deg, rgba(51, 65, 85, 0.1) 1px, transparent 1px);
      background-size: 50px 50px;
    }
    
    .register-card {
      background: rgba(30, 41, 59, 0.9);
      backdrop-filter: blur(20px);
      border: 1px solid rgba(51, 65, 85, 0.5);
      border-radius: 24px;
      padding: 3rem;
      width: 100%;
      max-width: 440px;
      position: relative;
      z-index: 1;
      box-shadow: 
        0 25px 50px -12px rgba(0, 0, 0, 0.5),
        inset 0 1px 0 rgba(255, 255, 255, 0.05);
    }
    
    .register-header {
      text-align: center;
      margin-bottom: 2.5rem;
    }
    
    .logo {
      width: 70px;
      height: 70px;
      background: linear-gradient(135deg, #6366f1, #8b5cf6);
      border-radius: 20px;
      display: flex;
      align-items: center;
      justify-content: center;
      margin: 0 auto 1.5rem;
      
      i {
        font-size: 2rem;
        color: white;
      }
    }
    
    h1 {
      font-size: 2rem;
      font-weight: 700;
      margin-bottom: 0.5rem;
    }
    
    .subtitle {
      color: #94a3b8;
      font-size: 1rem;
    }
    
    .form-group {
      margin-bottom: 1.25rem;
    }
    
    .form-label-custom {
      display: flex;
      align-items: center;
      gap: 0.5rem;
      margin-bottom: 0.75rem;
      color: #94a3b8;
      font-weight: 500;
      font-size: 0.9rem;
      
      i {
        font-size: 0.85rem;
      }
    }
    
    :host ::ng-deep {
      .p-inputtext {
        width: 100%;
        background: #0f172a;
        border: 1px solid #334155;
        border-radius: 12px;
        padding: 14px 18px;
        color: #f1f5f9;
        font-size: 1rem;
        transition: all 0.3s ease;
        
        &:enabled:focus {
          border-color: #14b8a6;
          box-shadow: 0 0 0 3px rgba(20, 184, 166, 0.2);
        }
        
        &::placeholder {
          color: #64748b;
        }
      }
      
      .p-password {
        width: 100%;
        
        .p-password-input {
          width: 100%;
        }
      }
      
      .p-dropdown {
        width: 100%;
        background: #0f172a;
        border: 1px solid #334155;
        border-radius: 12px;
        
        .p-dropdown-label {
          padding: 14px 18px;
          color: #f1f5f9;
        }
        
        &:not(.p-disabled):hover {
          border-color: #14b8a6;
        }
        
        &:not(.p-disabled).p-focus {
          border-color: #14b8a6;
          box-shadow: 0 0 0 3px rgba(20, 184, 166, 0.2);
        }
      }
      
      .p-dropdown-panel {
        background: #1e293b;
        border: 1px solid #334155;
        
        .p-dropdown-items {
          .p-dropdown-item {
            color: #f1f5f9;
            
            &:hover {
              background: rgba(20, 184, 166, 0.1);
            }
            
            &.p-highlight {
              background: rgba(20, 184, 166, 0.2);
              color: #14b8a6;
            }
          }
        }
      }
    }
    
    .register-footer {
      text-align: center;
      margin-top: 2rem;
      padding-top: 1.5rem;
      border-top: 1px solid #334155;
      color: #94a3b8;
      
      .link-primary {
        color: #14b8a6;
        text-decoration: none;
        font-weight: 600;
        transition: all 0.3s ease;
        
        &:hover {
          color: #0d9488;
          text-decoration: underline;
        }
      }
    }
    
    .w-100 {
      width: 100%;
    }
    
    .mt-4 {
      margin-top: 1.5rem;
    }
    
    .me-2 {
      margin-right: 0.5rem;
    }
  `]
})
export class RegisterComponent {
  private authService = inject(AuthService);
  private router = inject(Router);
  private messageService = inject(MessageService);

  username = '';
  email = '';
  password = '';
  role = 'User';
  loading = false;

  roles = [
    { label: 'User', value: 'User' },
    { label: 'Admin', value: 'Admin' }
  ];

  isValid(): boolean {
    return !!(this.username && this.email && this.password && this.role);
  }

  onRegister(): void {
    if (!this.isValid()) return;
    
    this.loading = true;
    this.authService.register({
      username: this.username,
      email: this.email,
      password: this.password,
      role: this.role
    }).subscribe({
      next: () => {
        this.messageService.add({
          severity: 'success',
          summary: 'Success!',
          detail: 'Account created successfully. Please login.'
        });
        setTimeout(() => {
          this.router.navigate(['/login']);
        }, 1500);
      },
      error: (err) => {
        this.loading = false;
        this.messageService.add({
          severity: 'error',
          summary: 'Registration Failed',
          detail: err.error?.error || 'Could not create account'
        });
      }
    });
  }
}

