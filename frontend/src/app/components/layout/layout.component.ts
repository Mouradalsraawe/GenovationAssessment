import { Component, inject } from '@angular/core';
import { CommonModule } from '@angular/common';
import { RouterLink, RouterLinkActive } from '@angular/router';
import { ButtonModule } from 'primeng/button';
import { TooltipModule } from 'primeng/tooltip';
import { AuthService } from '../../services/auth.service';

@Component({
  selector: 'app-layout',
  standalone: true,
  imports: [CommonModule, RouterLink, RouterLinkActive, ButtonModule, TooltipModule],
  template: `
    <div class="layout">
      <nav class="sidebar">
        <div class="brand">
          <div class="brand-logo">
            <i class="pi pi-box"></i>
          </div>
          <h2>Genovation</h2>
        </div>
        
        <div class="nav-section">
          <span class="nav-label">Main Menu</span>
          <div class="nav">
            <a routerLink="/dashboard" routerLinkActive="active">
              <i class="pi pi-home"></i>
              <span>Dashboard</span>
            </a>
            <a routerLink="/products" routerLinkActive="active">
              <i class="pi pi-shopping-bag"></i>
              <span>Products</span>
            </a>
          </div>
        </div>

        <div class="nav-section" *ngIf="authService.isAdmin()">
          <span class="nav-label">Administration</span>
          <div class="nav">
            <a routerLink="/users" routerLinkActive="active">
              <i class="pi pi-users"></i>
              <span>User Management</span>
            </a>
          </div>
        </div>

        <div class="nav-section">
          <span class="nav-label">Account</span>
          <div class="nav">
            <a routerLink="/profile" routerLinkActive="active">
              <i class="pi pi-user"></i>
              <span>My Profile</span>
            </a>
          </div>
        </div>
        
        <div class="user">
          <div class="user-avatar" [class.admin]="authService.isAdmin()">
            {{ getInitial() }}
          </div>
          <div class="user-info">
            <strong>{{ authService.currentUser()?.username }}</strong>
            <span class="role-badge" [class.admin]="authService.isAdmin()">
              {{ authService.currentUser()?.role }}
            </span>
          </div>
          <button class="logout-btn" (click)="logout()" pTooltip="Logout">
            <i class="pi pi-sign-out"></i>
          </button>
        </div>
      </nav>
      
      <main class="content">
        <ng-content></ng-content>
      </main>
    </div>
  `,
  styles: [`
    .layout {
      display: flex;
      min-height: 100vh;
    }
    
    .sidebar {
      width: 260px;
      background: linear-gradient(180deg, #1e293b 0%, #0f172a 100%);
      color: white;
      display: flex;
      flex-direction: column;
      position: fixed;
      height: 100vh;
      border-right: 1px solid rgba(255, 255, 255, 0.05);
    }
    
    .brand {
      padding: 24px 20px;
      border-bottom: 1px solid rgba(255, 255, 255, 0.05);
      display: flex;
      align-items: center;
      gap: 12px;
    }

    .brand-logo {
      width: 40px;
      height: 40px;
      background: linear-gradient(135deg, #6366f1, #8b5cf6);
      border-radius: 10px;
      display: flex;
      align-items: center;
      justify-content: center;
    }

    .brand-logo i {
      font-size: 20px;
      color: white;
    }
    
    .brand h2 {
      margin: 0;
      font-size: 20px;
      font-weight: 700;
      background: linear-gradient(135deg, #f1f5f9, #94a3b8);
      -webkit-background-clip: text;
      -webkit-text-fill-color: transparent;
    }

    .nav-section {
      padding: 16px 0;
      border-bottom: 1px solid rgba(255, 255, 255, 0.05);
    }

    .nav-label {
      display: block;
      padding: 0 20px 12px;
      font-size: 11px;
      text-transform: uppercase;
      letter-spacing: 1px;
      color: #64748b;
      font-weight: 600;
    }
    
    .nav {
      display: flex;
      flex-direction: column;
    }
    
    .nav a {
      padding: 12px 20px;
      color: #94a3b8;
      text-decoration: none;
      transition: all 0.2s;
      display: flex;
      align-items: center;
      gap: 12px;
      font-size: 14px;
      font-weight: 500;
    }

    .nav a i {
      font-size: 18px;
      width: 24px;
      text-align: center;
    }
    
    .nav a:hover {
      background: rgba(99, 102, 241, 0.1);
      color: #f1f5f9;
    }
    
    .nav a.active {
      background: linear-gradient(90deg, rgba(99, 102, 241, 0.2), transparent);
      color: #f1f5f9;
      border-left: 3px solid #6366f1;
    }

    .nav a.active i {
      color: #6366f1;
    }
    
    .user {
      margin-top: auto;
      padding: 16px 20px;
      border-top: 1px solid rgba(255, 255, 255, 0.05);
      display: flex;
      align-items: center;
      gap: 12px;
      background: rgba(0, 0, 0, 0.2);
    }

    .user-avatar {
      width: 40px;
      height: 40px;
      border-radius: 10px;
      background: linear-gradient(135deg, #6366f1, #8b5cf6);
      display: flex;
      align-items: center;
      justify-content: center;
      font-weight: 700;
      font-size: 16px;
    }

    .user-avatar.admin {
      background: linear-gradient(135deg, #ef4444, #dc2626);
    }
    
    .user-info {
      flex: 1;
      display: flex;
      flex-direction: column;
      gap: 4px;
      min-width: 0;
    }
    
    .user-info strong {
      font-size: 14px;
      font-weight: 600;
      white-space: nowrap;
      overflow: hidden;
      text-overflow: ellipsis;
    }
    
    .role-badge {
      font-size: 11px;
      padding: 2px 8px;
      background: rgba(99, 102, 241, 0.2);
      color: #a5b4fc;
      border-radius: 4px;
      width: fit-content;
      font-weight: 500;
    }

    .role-badge.admin {
      background: rgba(239, 68, 68, 0.2);
      color: #fca5a5;
    }
    
    .logout-btn {
      width: 36px;
      height: 36px;
      background: rgba(239, 68, 68, 0.1);
      border: 1px solid rgba(239, 68, 68, 0.2);
      color: #f87171;
      border-radius: 8px;
      cursor: pointer;
      display: flex;
      align-items: center;
      justify-content: center;
      transition: all 0.2s;
    }
    
    .logout-btn:hover {
      background: #ef4444;
      border-color: #ef4444;
      color: white;
    }
    
    .content {
      flex: 1;
      margin-left: 260px;
      background: #f1f5f9;
      min-height: 100vh;
    }
  `]
})
export class LayoutComponent {
  authService = inject(AuthService);

  getInitial(): string {
    return this.authService.currentUser()?.username?.charAt(0).toUpperCase() || '?';
  }

  logout(): void {
    this.authService.logout();
  }
}