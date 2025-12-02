import { Component, inject } from '@angular/core';
import { CommonModule } from '@angular/common';
import { FormsModule } from '@angular/forms';
import { Router, RouterLink } from '@angular/router';
import { InputTextModule } from 'primeng/inputtext';
import { ButtonModule } from 'primeng/button';
import { PasswordModule } from 'primeng/password';
import { MessageService } from 'primeng/api';
import { ToastModule } from 'primeng/toast';
import { AuthService } from '../../services/auth.service';

@Component({
  selector: 'app-login',
  standalone: true,
  imports: [
    CommonModule,
    FormsModule,
    RouterLink,
    InputTextModule,
    ButtonModule,
    PasswordModule,
    ToastModule
  ],
  providers: [MessageService],
  template: `
    <p-toast></p-toast>
    <div class="login-page">
      <div class="login-box">
        <h1>Login</h1>
        
        <form (ngSubmit)="onLogin()">
          <input
            type="text"
            pInputText
            [(ngModel)]="username"
            name="username"
            placeholder="Username"
            [disabled]="loading"
          />
          
          <p-password
            [(ngModel)]="password"
            name="password"
            [feedback]="false"
            [toggleMask]="true"
            placeholder="Password"
            [disabled]="loading"
          ></p-password>
          
          <button
            type="submit"
            [disabled]="loading || !username || !password"
          >
            <span *ngIf="!loading">Sign In</span>
            <span *ngIf="loading">Loading...</span>
          </button>
        </form>
		 <!-- Demo Info -->
          <div class="demo-info">
            <p class="demo-label">Demo Accounts : UserName/Password</p>
            <div class="demo-accounts">
              <div class="demo-account">
                <span class="role">Admin : </span>
                <span class="credentials">admin/Admin123!</span>
              </div>
              <div class="demo-account">
                <span class="role">User : </span>
                <span class="credentials">user/User123!</span>
              </div>
            </div>
      </div>
    </div>
  `,
  styles: [`
    .login-page {
      min-height: 100vh;
      display: flex;
      align-items: center;
      justify-content: center;
      background: #f5f5f5;
    }
    
    .login-box {
      background: white;
      padding: 40px;
      border-radius: 8px;
      box-shadow: 0 2px 10px rgba(0,0,0,0.1);
      width: 100%;
      max-width: 400px;
    }
    
    h1 {
      margin: 0 0 30px 0;
      text-align: center;
      color: #333;
    }
    
    form {
      display: flex;
      flex-direction: column;
      gap: 15px;
    }
    
    :host ::ng-deep {
      .p-inputtext,
      .p-password input {
        width: 100%;
        padding: 12px;
        border: 1px solid #ddd;
        border-radius: 4px;
        font-size: 14px;
      }
      
      .p-inputtext:focus,
      .p-password input:focus {
        outline: none;
        border-color: #007bff;
      }
      
      .p-password {
        width: 100%;
      }
    }
    
    button {
      padding: 12px;
      background: #007bff;
      color: white;
      border: none;
      border-radius: 4px;
      font-size: 14px;
      cursor: pointer;
      margin-top: 10px;
    }
    
    button:hover:not(:disabled) {
      background: #0056b3;
    }
    
    button:disabled {
      opacity: 0.5;
      cursor: not-allowed;
    }
	
	.demo-info {
  color: #ffffff; /* White text for everything inside (optional) */
}

.demo-label {
  color: #ff9800; /* Orange */
  font-weight: bold;
}

.demo-accounts .role {
  color: #4CAF50; /* Green for role text */
  font-weight: bold;
}

.demo-accounts .credentials {
  color: #03A9F4; /* Blue for credentials */
}
  `]
})
export class LoginComponent {
  private authService = inject(AuthService);
  private router = inject(Router);
  private messageService = inject(MessageService);

  username = '';
  password = '';
  loading = false;

  onLogin(): void {
    if (!this.username || !this.password) return;
    
    this.loading = true;
    this.authService.login({ username: this.username, password: this.password })
      .subscribe({
        next: () => {
          this.messageService.add({
            severity: 'success',
            summary: 'Welcome!',
            detail: 'Login successful'
          });
          this.router.navigate(['/products']);
        },
        error: (err) => {
          this.loading = false;
          this.messageService.add({
            severity: 'error',
            summary: 'Login Failed',
            detail: err.error?.error || 'Invalid credentials'
          });
        }
      });
  }
}