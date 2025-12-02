import { Component, inject, OnInit, signal, ViewChild } from '@angular/core';
import { CommonModule, CurrencyPipe, DatePipe } from '@angular/common';
import { FormsModule } from '@angular/forms';
import { TableModule, Table } from 'primeng/table';
import { ButtonModule } from 'primeng/button';
import { DialogModule } from 'primeng/dialog';
import { InputTextModule } from 'primeng/inputtext';
import { InputNumberModule } from 'primeng/inputnumber';
import { InputTextareaModule } from 'primeng/inputtextarea';
import { TooltipModule } from 'primeng/tooltip';
import { TagModule } from 'primeng/tag';
import { MessageService } from 'primeng/api';
import { LayoutComponent } from '../../components/layout/layout.component';
import { ProductService } from '../../services/product.service';
import { AuthService } from '../../services/auth.service';
import { Product, CreateProductDto, UpdateProductDto } from '../../models/product.model';

@Component({
  selector: 'app-products',
  standalone: true,
  imports: [
    CommonModule,
    FormsModule,
    TableModule,
    ButtonModule,
    DialogModule,
    InputTextModule,
    InputNumberModule,
    InputTextareaModule,
    TooltipModule,
    TagModule,
    LayoutComponent,
    CurrencyPipe,
    DatePipe
  ],
  template: `
    <app-layout>
      <div class="products">
        <div class="header">
          <h1>Products</h1>
          <button 
            *ngIf="authService.isAdmin()"
            (click)="openCreateDialog()"
          >
            Add Product sss
          </button>
        </div>
        
        <div class="table-container">
          <input 
            type="text" 
            pInputText 
            placeholder="Search..."
            [(ngModel)]="searchValue"
            (input)="onSearch($event)"
          />
          
          <p-table 
            #dt
            [value]="products()"
            [paginator]="true"
            [rows]="10"
            [loading]="loading()"
          >
            <ng-template pTemplate="header">
              <tr>
                <th>Name</th>
                <th>Description</th>
                <th>Price</th>
                <th>Date</th>
                <th *ngIf="authService.isAdmin()">Actions</th>
              </tr>
            </ng-template>
            
            <ng-template pTemplate="body" let-product>
              <tr>
                <td>{{ product.name }}</td>
                <td>{{ product.description || '-' }}</td>
                <td>{{ product.price | currency:'USD' }}</td>
                <td>{{ product.createdAt | date:'short' }}</td>
                <td *ngIf="authService.isAdmin()">
                  <button 
                    pButton 
                    icon="pi pi-pencil"
                    class="p-button-text"
                    (click)="openEditDialog(product)"
                  ></button>
                  <button 
                    pButton 
                    icon="pi pi-trash"
                    class="p-button-text p-button-danger"
                    (click)="confirmDelete(product)"
                  ></button>
                </td>
              </tr>
            </ng-template>
            
            <ng-template pTemplate="emptymessage">
              <tr>
                <td [attr.colspan]="authService.isAdmin() ? 5 : 4">
                  No products found
                </td>
              </tr>
            </ng-template>
          </p-table>
        </div>
        
        <!-- Form Dialog -->
        <p-dialog
          [(visible)]="dialogVisible"
          [header]="editMode ? 'Edit Product' : 'Add Product'"
          [modal]="true"
          [style]="{width: '450px'}"
        >
          <div class="form">
            <div class="field">
              <label>Name *</label>
              <input 
                type="text" 
                pInputText 
                [(ngModel)]="formData.name"
                placeholder="Product name"
              />
            </div>
            
            <div class="field">
              <label>Description</label>
              <textarea
                pTextarea
                [(ngModel)]="formData.description"
                placeholder="Description"
                [rows]="3"
              ></textarea>
            </div>
            
            <div class="field">
              <label>Price *</label>
              <p-inputNumber 
                [(ngModel)]="formData.price"
                mode="currency" 
                currency="USD"
                [min]="0"
              ></p-inputNumber>
            </div>
          </div>
          
          <ng-template pTemplate="footer">
            <button (click)="closeDialog()">Cancel</button>
            <button 
              (click)="saveProduct()"
              [disabled]="!isFormValid()"
            >
              {{ editMode ? 'Update' : 'Create' }}
            </button>
          </ng-template>
        </p-dialog>
        
        <!-- Delete Dialog -->
        <p-dialog
          [(visible)]="deleteDialogVisible"
          header="Delete Product"
          [modal]="true"
          [style]="{width: '400px'}"
        >
          <p>Delete <strong>{{ productToDelete?.name }}</strong>?</p>
          
          <ng-template pTemplate="footer">
            <button (click)="deleteDialogVisible = false">Cancel</button>
            <button class="danger" (click)="deleteProduct()">Delete</button>
          </ng-template>
        </p-dialog>
      </div>
    </app-layout>
  `,
  styles: [`
    .products {
      padding: 20px;
      max-width: 1400px;
      margin: 0 auto;
    }
    
    .header {
      display: flex;
      justify-content: space-between;
      align-items: center;
      margin-bottom: 20px;
    }
    
    h1 {
      margin: 0;
      color: #333;
    }
    
    button {
      padding: 10px 20px;
      background: #007bff;
      color: white;
      border: none;
      border-radius: 4px;
      cursor: pointer;
    }
    
    button:hover:not(:disabled) {
      background: #0056b3;
    }
    
    button:disabled {
      opacity: 0.5;
      cursor: not-allowed;
    }
    
    button.danger {
      background: #dc3545;
    }
    
    button.danger:hover {
      background: #c82333;
    }
    
    .table-container {
      background: white;
      padding: 20px;
      border-radius: 8px;
      box-shadow: 0 2px 4px rgba(0,0,0,0.1);
    }
    
    input[type="text"] {
      width: 100%;
      max-width: 300px;
      padding: 8px 12px;
      margin-bottom: 15px;
      border: 1px solid #ddd;
      border-radius: 4px;
    }
    
    :host ::ng-deep {
      .p-datatable {
        .p-datatable-thead > tr > th {
          background: #f8f9fa;
          padding: 12px;
          border-bottom: 2px solid #dee2e6;
        }
        
        .p-datatable-tbody > tr > td {
          padding: 12px;
        }
      }
      
      .p-inputtext,
      .p-inputnumber-input,
      .p-inputtextarea {
        width: 100%;
        padding: 8px 12px;
        border: 1px solid #ddd;
        border-radius: 4px;
      }
      
      .p-inputnumber {
        width: 100%;
      }
      
      .p-dialog .p-dialog-footer {
        display: flex;
        gap: 10px;
        justify-content: flex-end;
      }
    }
    
    .form {
      display: flex;
      flex-direction: column;
      gap: 15px;
    }
    
    .field {
      display: flex;
      flex-direction: column;
      gap: 5px;
    }
    
    .field label {
      font-weight: 600;
      color: #333;
      font-size: 14px;
    }
  `]
})
export class ProductsComponent implements OnInit {
  @ViewChild('dt') table!: Table;
  
  authService = inject(AuthService);
  private productService = inject(ProductService);
  private messageService = inject(MessageService);
  
  products = signal<Product[]>([]);
  loading = signal(false);
  searchValue = '';
  
  dialogVisible = false;
  deleteDialogVisible = false;
  editMode = false;
  
  formData: CreateProductDto = {
    name: '',
    description: null,
    price: 0
  };
  
  selectedProduct: Product | null = null;
  productToDelete: Product | null = null;

  ngOnInit(): void {
    this.loadProducts();
  }

  loadProducts(): void {
    this.loading.set(true);
    this.productService.getAll().subscribe({
      next: (data) => {
        this.products.set(data);
        this.loading.set(false);
      },
      error: (err) => {
        this.loading.set(false);
        this.messageService.add({
          severity: 'error',
          summary: 'Error',
          detail: 'Failed to load products'
        });
      }
    });
  }

  onSearch(event: Event): void {
    const value = (event.target as HTMLInputElement).value;
    this.table.filterGlobal(value, 'contains');
  }

  openCreateDialog(): void {
    this.editMode = false;
    this.formData = { name: '', description: null, price: 0 };
    this.selectedProduct = null;
    this.dialogVisible = true;
  }

  openEditDialog(product: Product): void {
    this.editMode = true;
    this.selectedProduct = product;
    this.formData = {
      name: product.name,
      description: product.description,
      price: product.price
    };
    this.dialogVisible = true;
  }

  closeDialog(): void {
    this.dialogVisible = false;
    this.formData = { name: '', description: null, price: 0 };
    this.selectedProduct = null;
  }

  isFormValid(): boolean {
    return !!(this.formData.name && this.formData.price >= 0);
  }

  saveProduct(): void {
    if (!this.isFormValid()) return;

    if (this.editMode && this.selectedProduct) {
      this.productService.update(this.selectedProduct.id, this.formData as UpdateProductDto)
        .subscribe({
          next: () => {
            this.messageService.add({
              severity: 'success',
              summary: 'Success',
              detail: 'Product updated successfully'
            });
            this.loadProducts();
            this.closeDialog();
          },
          error: (err) => {
            this.messageService.add({
              severity: 'error',
              summary: 'Error',
              detail: err.error?.error || 'Failed to update product'
            });
          }
        });
    } else {
      this.productService.create(this.formData)
        .subscribe({
          next: () => {
            this.messageService.add({
              severity: 'success',
              summary: 'Success',
              detail: 'Product created successfully'
            });
            this.loadProducts();
            this.closeDialog();
          },
          error: (err) => {
            this.messageService.add({
              severity: 'error',
              summary: 'Error',
              detail: err.error?.error || 'Failed to create product'
            });
          }
        });
    }
  }

  confirmDelete(product: Product): void {
    this.productToDelete = product;
    this.deleteDialogVisible = true;
  }

  deleteProduct(): void {
    if (!this.productToDelete) return;

    this.productService.delete(this.productToDelete.id)
      .subscribe({
        next: () => {
          this.messageService.add({
            severity: 'success',
            summary: 'Success',
            detail: 'Product deleted successfully'
          });
          this.loadProducts();
          this.deleteDialogVisible = false;
          this.productToDelete = null;
        },
        error: (err) => {
          this.messageService.add({
            severity: 'error',
            summary: 'Error',
            detail: err.error?.error || 'Failed to delete product'
          });
        }
      });
  }
}