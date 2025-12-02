import { Component, inject, OnInit, signal } from '@angular/core';
import { CommonModule } from '@angular/common';
import { RouterLink } from '@angular/router';
import { CardModule } from 'primeng/card';
import { ButtonModule } from 'primeng/button';
import { AuthService } from '../../services/auth.service';
import { ProductService } from '../../services/product.service';
import { LayoutComponent } from '../../components/layout/layout.component';

@Component({
  selector: 'app-dashboard',
  standalone: true,
  imports: [CommonModule, RouterLink, CardModule, ButtonModule, LayoutComponent],
  template: `
    <app-layout>
      <div class="dashboard">
        <h1>Dashboard</h1>
        
        <div class="stats">
          <div class="stat">
            <h3>{{ productCount() }}</h3>
            <p>Products</p>
          </div>
          
          <div class="stat">
            <h3>{{ authService.currentUser()?.role }}</h3>
            <p>Role</p>
          </div>
          
          <div class="stat">
            <h3>{{ authService.isAdmin() ? 'Full' : 'View' }}</h3>
            <p>Access</p>
          </div>
        </div>
        
        <div class="actions">
          <a routerLink="/products" class="action">
            <i class="pi pi-list"></i>
            <span>View Products</span>
          </a>
          
          <a *ngIf="authService.isAdmin()" routerLink="/products" [queryParams]="{action: 'create'}" class="action">
            <i class="pi pi-plus"></i>
            <span>Add Product</span>
          </a>
        </div>
      </div>
    </app-layout>
  `,
  styles: [`
    .dashboard {
      padding: 20px;
      max-width: 1200px;
      margin: 0 auto;
    }
    
    h1 {
      margin-bottom: 30px;
      color: #333;
    }
    
    .stats {
      display: grid;
      grid-template-columns: repeat(auto-fit, minmax(200px, 1fr));
      gap: 20px;
      margin-bottom: 40px;
    }
    
    .stat {
      background: white;
      padding: 20px;
      border-radius: 8px;
      box-shadow: 0 2px 4px rgba(0,0,0,0.1);
    }
    
    .stat h3 {
      font-size: 28px;
      margin: 0 0 5px 0;
      color: #007bff;
    }
    
    .stat p {
      margin: 0;
      color: #666;
      font-size: 14px;
    }
    
    .actions {
      display: flex;
      gap: 15px;
      flex-wrap: wrap;
    }
    
    .action {
      display: flex;
      align-items: center;
      gap: 10px;
      padding: 12px 20px;
      background: #007bff;
      color: white;
      border-radius: 4px;
      text-decoration: none;
      transition: background 0.2s;
    }
    
    .action:hover {
      background: #0056b3;
    }
    
    .action i {
      font-size: 16px;
    }
  `]
})
export class DashboardComponent implements OnInit {
  authService = inject(AuthService);
  private productService = inject(ProductService);
  
  productCount = signal(0);

  ngOnInit(): void {
    this.loadProductCount();
  }

  private loadProductCount(): void {
    this.productService.getAll().subscribe({
      next: (products) => {
        this.productCount.set(products.length);
      }
    });
  }
}