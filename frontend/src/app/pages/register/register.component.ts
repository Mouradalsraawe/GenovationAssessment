import { Component, inject } from '@angular/core';
import { CommonModule } from '@angular/common';
import { FormBuilder, FormGroup, ReactiveFormsModule, Validators, AbstractControl, ValidationErrors } from '@angular/forms';
import { Router, RouterLink } from '@angular/router';
import { InputTextModule } from 'primeng/inputtext';
import { ButtonModule } from 'primeng/button';
import { PasswordModule } from 'primeng/password';
import { MessageService } from 'primeng/api';
import { ToastModule } from 'primeng/toast';
import { AuthService } from '../../services/auth.service';

@Component({
  selector: 'app-register',
  standalone: true,
  imports: [
    CommonModule,
    ReactiveFormsModule,
    RouterLink,
    InputTextModule,
    ButtonModule,
    PasswordModule,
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
        
        <form [formGroup]="registerForm" (ngSubmit)="onRegister()" class="register-form">
          <div class="form-group">
            <label class="form-label-custom" for="username">
              <i class="pi pi-user"></i> Username
            </label>
            <input
              type="text"
              pInputText
              id="username"
              formControlName="username"
              class="w-100"
              placeholder="Choose a username (3-50 characters)"
              [class.ng-invalid]="isFieldInvalid('username')"
            />
            <div class="validation-messages" *ngIf="isFieldInvalid('username')">
              <small class="error" *ngIf="registerForm.get('username')?.errors?.['required']">
                <i class="pi pi-exclamation-circle"></i> Username is required
              </small>
              <small class="error" *ngIf="registerForm.get('username')?.errors?.['minlength']">
                <i class="pi pi-exclamation-circle"></i> Minimum 3 characters required
              </small>
              <small class="error" *ngIf="registerForm.get('username')?.errors?.['maxlength']">
                <i class="pi pi-exclamation-circle"></i> Maximum 50 characters allowed
              </small>
              <small class="error" *ngIf="registerForm.get('username')?.errors?.['pattern']">
                <i class="pi pi-exclamation-circle"></i> Only letters, numbers, and underscores allowed
              </small>
            </div>
          </div>
          
          <div class="form-group">
            <label class="form-label-custom" for="email">
              <i class="pi pi-envelope"></i> Email
            </label>
            <input
              type="email"
              pInputText
              id="email"
              formControlName="email"
              class="w-100"
              placeholder="Enter your email address"
              [class.ng-invalid]="isFieldInvalid('email')"
            />
            <div class="validation-messages" *ngIf="isFieldInvalid('email')">
              <small class="error" *ngIf="registerForm.get('email')?.errors?.['required']">
                <i class="pi pi-exclamation-circle"></i> Email is required
              </small>
              <small class="error" *ngIf="registerForm.get('email')?.errors?.['email']">
                <i class="pi pi-exclamation-circle"></i> Please enter a valid email address
              </small>
            </div>
          </div>
          
          <div class="form-group">
            <label class="form-label-custom" for="password">
              <i class="pi pi-lock"></i> Password
            </label>
            <p-password
              id="password"
              formControlName="password"
              [feedback]="true"
              [toggleMask]="true"
              styleClass="w-100"
              inputStyleClass="w-100"
              placeholder="Create a strong password"
              [class.ng-invalid]="isFieldInvalid('password')"
            ></p-password>
            <div class="validation-messages" *ngIf="isFieldInvalid('password')">
              <small class="error" *ngIf="registerForm.get('password')?.errors?.['required']">
                <i class="pi pi-exclamation-circle"></i> Password is required
              </small>
              <small class="error" *ngIf="registerForm.get('password')?.errors?.['minlength']">
                <i class="pi pi-exclamation-circle"></i> Minimum 8 characters required
              </small>
              <small class="error" *ngIf="registerForm.get('password')?.errors?.['pattern']">
                <i class="pi pi-exclamation-circle"></i> Must contain uppercase, lowercase, number, and special character
              </small>
            </div>
            <div class="password-requirements" *ngIf="!isFieldInvalid('password')">
              <small>Password must contain:</small>
              <ul>
                <li [class.valid]="hasMinLength()">At least 8 characters</li>
                <li [class.valid]="hasUppercase()">One uppercase letter</li>
                <li [class.valid]="hasLowercase()">One lowercase letter</li>
                <li [class.valid]="hasNumber()">One number</li>
                <li [class.valid]="hasSpecial()">One special character (!&#64;#$%^&*)</li>
              </ul>
            </div>
          </div>
          
          <div class="form-group">
            <label class="form-label-custom" for="confirmPassword">
              <i class="pi pi-lock"></i> Confirm Password
            </label>
            <p-password
              id="confirmPassword"
              formControlName="confirmPassword"
              [feedback]="false"
              [toggleMask]="true"
              styleClass="w-100"
              inputStyleClass="w-100"
              placeholder="Confirm your password"
              [class.ng-invalid]="isFieldInvalid('confirmPassword')"
            ></p-password>
            <div class="validation-messages" *ngIf="isFieldInvalid('confirmPassword')">
              <small class="error" *ngIf="registerForm.get('confirmPassword')?.errors?.['required']">
                <i class="pi pi-exclamation-circle"></i> Please confirm your password
              </small>
              <small class="error" *ngIf="registerForm.get('confirmPassword')?.errors?.['passwordMismatch']">
                <i class="pi pi-exclamation-circle"></i> Passwords do not match
              </small>
            </div>
          </div>
          
          <button
            type="submit"
            class="btn-primary-custom w-100 mt-4"
            [disabled]="loading || registerForm.invalid"
          >
            <span *ngIf="!loading">
              <i class="pi pi-user-plus me-2"></i> Create Account
            </span>
            <span *ngIf="loading">
              <i class="pi pi-spinner pi-spin me-2"></i> Creating...
            </span>
          </button>

          <div class="form-summary" *ngIf="registerForm.invalid && registerForm.touched">
            <i class="pi pi-info-circle"></i>
            Please fix the errors above to continue
          </div>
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
      background: #0f172a;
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
      max-width: 480px;
      position: relative;
      z-index: 1;
      box-shadow: 
        0 25px 50px -12px rgba(0, 0, 0, 0.5),
        inset 0 1px 0 rgba(255, 255, 255, 0.05);
    }
    
    .register-header {
      text-align: center;
      margin-bottom: 2rem;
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
    }

    .logo i {
      font-size: 2rem;
      color: white;
    }
    
    h1 {
      font-size: 2rem;
      font-weight: 700;
      margin-bottom: 0.5rem;
      background: linear-gradient(135deg, #f1f5f9, #94a3b8);
      -webkit-background-clip: text;
      -webkit-text-fill-color: transparent;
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
    }

    .form-label-custom i {
      font-size: 0.85rem;
      color: #14b8a6;
    }

    .validation-messages {
      margin-top: 8px;
    }

    .error {
      display: flex;
      align-items: center;
      gap: 6px;
      color: #f87171;
      font-size: 12px;
      margin-bottom: 4px;
    }

    .error i {
      font-size: 12px;
    }

    .password-requirements {
      margin-top: 12px;
      padding: 12px;
      background: rgba(20, 184, 166, 0.1);
      border-radius: 8px;
      border: 1px solid rgba(20, 184, 166, 0.2);
    }

    .password-requirements small {
      color: #94a3b8;
      font-size: 12px;
    }

    .password-requirements ul {
      margin: 8px 0 0;
      padding-left: 20px;
      list-style: none;
    }

    .password-requirements li {
      color: #64748b;
      font-size: 12px;
      margin-bottom: 4px;
      position: relative;
    }

    .password-requirements li::before {
      content: '○';
      position: absolute;
      left: -16px;
      color: #64748b;
    }

    .password-requirements li.valid {
      color: #14b8a6;
    }

    .password-requirements li.valid::before {
      content: '●';
      color: #14b8a6;
    }

    .form-summary {
      margin-top: 16px;
      padding: 12px;
      background: rgba(239, 68, 68, 0.1);
      border: 1px solid rgba(239, 68, 68, 0.3);
      border-radius: 8px;
      color: #fca5a5;
      font-size: 13px;
      display: flex;
      align-items: center;
      gap: 8px;
    }

    .btn-primary-custom {
      width: 100%;
      padding: 14px 24px;
      background: linear-gradient(135deg, #14b8a6, #0891b2);
      border: none;
      border-radius: 12px;
      color: white;
      font-weight: 600;
      font-size: 1rem;
      cursor: pointer;
      transition: all 0.3s ease;
      display: flex;
      align-items: center;
      justify-content: center;
      gap: 8px;
    }

    .btn-primary-custom:hover:not(:disabled) {
      transform: translateY(-2px);
      box-shadow: 0 8px 20px rgba(20, 184, 166, 0.4);
    }

    .btn-primary-custom:disabled {
      opacity: 0.5;
      cursor: not-allowed;
      transform: none;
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
      }

      .p-inputtext:enabled:focus {
        border-color: #14b8a6;
        box-shadow: 0 0 0 3px rgba(20, 184, 166, 0.2);
      }

      .p-inputtext.ng-invalid.ng-touched {
        border-color: #ef4444;
      }

      .p-inputtext::placeholder {
        color: #64748b;
      }
      
      .p-password {
        width: 100%;
        
        .p-password-input {
          width: 100%;
        }
      }
    }
    
    .register-footer {
      text-align: center;
      margin-top: 2rem;
      padding-top: 1.5rem;
      border-top: 1px solid #334155;
      color: #94a3b8;
    }

    .register-footer .link-primary {
      color: #14b8a6;
      text-decoration: none;
      font-weight: 600;
      transition: all 0.3s ease;
    }

    .register-footer .link-primary:hover {
      color: #0d9488;
      text-decoration: underline;
    }
    
    .w-100 { width: 100%; }
    .mt-4 { margin-top: 1.5rem; }
    .me-2 { margin-right: 0.5rem; }
  `]
})
export class RegisterComponent {
  private authService = inject(AuthService);
  private router = inject(Router);
  private messageService = inject(MessageService);
  private fb = inject(FormBuilder);

  loading = false;

  registerForm: FormGroup = this.fb.group({
    username: ['', [
      Validators.required,
      Validators.minLength(3),
      Validators.maxLength(50),
      Validators.pattern(/^[a-zA-Z0-9_]+$/)
    ]],
    email: ['', [
      Validators.required,
      Validators.email
    ]],
    password: ['', [
      Validators.required,
      Validators.minLength(8),
      Validators.pattern(/^(?=.*[a-z])(?=.*[A-Z])(?=.*\d)(?=.*[!@#$%^&*]).+$/)
    ]],
    confirmPassword: ['', [
      Validators.required
    ]]
  }, { validators: this.passwordMatchValidator });

  passwordMatchValidator(control: AbstractControl): ValidationErrors | null {
    const password = control.get('password');
    const confirmPassword = control.get('confirmPassword');
    
    if (password && confirmPassword && password.value !== confirmPassword.value) {
      confirmPassword.setErrors({ passwordMismatch: true });
      return { passwordMismatch: true };
    }
    return null;
  }

  isFieldInvalid(fieldName: string): boolean {
    const field = this.registerForm.get(fieldName);
    return !!(field && field.invalid && (field.dirty || field.touched));
  }

  // Password strength helpers
  hasMinLength(): boolean {
    return (this.registerForm.get('password')?.value?.length || 0) >= 8;
  }

  hasUppercase(): boolean {
    return /[A-Z]/.test(this.registerForm.get('password')?.value || '');
  }

  hasLowercase(): boolean {
    return /[a-z]/.test(this.registerForm.get('password')?.value || '');
  }

  hasNumber(): boolean {
    return /\d/.test(this.registerForm.get('password')?.value || '');
  }

  hasSpecial(): boolean {
    return /[!@#$%^&*]/.test(this.registerForm.get('password')?.value || '');
  }

  onRegister(): void {
    if (this.registerForm.invalid) {
      this.registerForm.markAllAsTouched();
      return;
    }
    
    this.loading = true;
    const formValue = this.registerForm.value;
    
    this.authService.register({
      username: formValue.username,
      email: formValue.email,
      password: formValue.password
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
