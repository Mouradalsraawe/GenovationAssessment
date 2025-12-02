import { Component, inject } from '@angular/core';
import { CommonModule } from '@angular/common';
import { RouterLink, RouterLinkActive } from '@angular/router';
import { ButtonModule } from 'primeng/button';
import { AuthService } from '../../services/auth.service';

@Component({
  selector: 'app-layout',
  standalone: true,
  imports: [CommonModule, RouterLink, RouterLinkActive, ButtonModule],
  template: `
    <div class="layout">
      <nav class="sidebar">
        <div class="brand">
          <h2>Genovation</h2>
        </div>
        
        <div class="nav">
          <a routerLink="/dashboard" routerLinkActive="active">Dashboard</a>
          <a routerLink="/products" routerLinkActive="active">Products</a>
        </div>
        
        <div class="user">
          <div class="user-info">
            <strong>{{ authService.currentUser()?.username }}</strong>
            <span>{{ authService.currentUser()?.role }}</span>
          </div>
          <button (click)="logout()">Logout</button>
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
      width: 250px;
      background: #2c3e50;
      color: white;
      display: flex;
      flex-direction: column;
      position: fixed;
      height: 100vh;
    }
    
    .brand {
      padding: 20px;
      border-bottom: 1px solid rgba(255,255,255,0.1);
    }
    
    .brand h2 {
      margin: 0;
      font-size: 20px;
    }
    
    .nav {
      flex: 1;
      padding: 20px 0;
      display: flex;
      flex-direction: column;
    }
    
    .nav a {
      padding: 12px 20px;
      color: rgba(255,255,255,0.8);
      text-decoration: none;
      transition: all 0.2s;
    }
    
    .nav a:hover {
      background: rgba(255,255,255,0.1);
      color: white;
    }
    
    .nav a.active {
      background: rgba(255,255,255,0.15);
      color: white;
      border-left: 3px solid #3498db;
    }
    
    .user {
      padding: 15px;
      border-top: 1px solid rgba(255,255,255,0.1);
      display: flex;
      align-items: center;
      justify-content: space-between;
      gap: 10px;
    }
    
    .user-info {
      display: flex;
      flex-direction: column;
      gap: 2px;
    }
    
    .user-info strong {
      font-size: 14px;
    }
    
    .user-info span {
      font-size: 12px;
      color: rgba(255,255,255,0.6);
    }
    
    .user button {
      padding: 8px 15px;
      background: #e74c3c;
      color: white;
      border: none;
      border-radius: 4px;
      cursor: pointer;
      font-size: 13px;
    }
    
    .user button:hover {
      background: #c0392b;
    }
    
    .content {
      flex: 1;
      margin-left: 250px;
      background: #ecf0f1;
    }
  `]
})
export class LayoutComponent {
  authService = inject(AuthService);

  logout(): void {
    this.authService.logout();
  }
}