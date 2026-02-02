import { Component, OnInit } from '@angular/core';
import { CommonModule } from '@angular/common';
import { RouterModule } from '@angular/router';
import { ProductService } from '../../../core/services/product.service';
import { Product } from '../../../core/models/product.model';

@Component({
  selector: 'app-product-list',
  standalone: true,
  imports: [CommonModule, RouterModule],
  template: `
    <div class="product-list">
      <div class="page-header">
        <h1>Produtos</h1>
        <a routerLink="/products/new" class="btn btn-primary">Novo Produto</a>
      </div>

      <div class="alert alert-danger" *ngIf="error">{{ error }}</div>

      <div class="card">
        <div *ngIf="loading" class="text-center" style="padding: 40px;">
          <div class="spinner"></div>
          <p style="margin-top: 16px; color: var(--text-muted);">Carregando produtos...</p>
        </div>
        
        <div *ngIf="!loading">
          <table class="table">
            <thead>
              <tr>
                <th>Nome</th>
                <th>Categoria</th>
                <th>Preço</th>
                <th>Estoque</th>
                <th>Status</th>
                <th>Ações</th>
              </tr>
            </thead>
            <tbody>
              <tr *ngFor="let product of products">
                <td>{{ product.name }}</td>
                <td>{{ product.category || '-' }}</td>
                <td>R$ {{ product.price.toFixed(2) }}</td>
                <td [class]="product.stockQuantity <= (product.minStockLevel || 0) ? 'text-danger' : ''">
                  {{ product.stockQuantity }}
                </td>
                <td>
                  <span [class]="product.isActive ? 'badge-success' : 'badge-danger'">
                    {{ product.isActive ? 'Ativo' : 'Inativo' }}
                  </span>
                </td>
                <td>
                  <div class="action-buttons">
                    <a [routerLink]="['/products', product.id, 'edit']" class="btn btn-secondary btn-sm">Editar</a>
                    <button class="btn btn-danger btn-sm" (click)="deleteProduct(product.id)">Excluir</button>
                  </div>
                </td>
              </tr>
            </tbody>
          </table>
          <p *ngIf="products.length === 0 && !loading" class="text-center empty-message">Nenhum produto encontrado.</p>
        </div>
      </div>
    </div>
  `,
  styles: [`
    .product-list h1 {
      font-size: 28px;
      font-weight: 700;
      margin-bottom: 24px;
      color: var(--text-primary);
    }

    .page-header {
      display: flex;
      justify-content: space-between;
      align-items: center;
      margin-bottom: 24px;
      flex-wrap: wrap;
      gap: 16px;
    }

    .text-danger {
      color: #fca5a5;
      font-weight: 600;
    }

    .empty-message {
      margin-top: 20px;
      padding-top: 16px;
      color: var(--text-muted);
    }

    .table {
      table-layout: fixed;
      width: 100%;
    }

    .table th:nth-child(1),
    .table td:nth-child(1) {
      width: 20%;
    }

    .table th:nth-child(2),
    .table td:nth-child(2) {
      width: 15%;
    }

    .table th:nth-child(3),
    .table td:nth-child(3) {
      width: 12%;
    }

    .table th:nth-child(4),
    .table td:nth-child(4) {
      width: 10%;
    }

    .table th:nth-child(5),
    .table td:nth-child(5) {
      width: 10%;
    }

    .table th:nth-child(6),
    .table td:nth-child(6) {
      width: 33%;
    }

    .action-buttons {
      display: flex;
      gap: 8px;
      flex-wrap: wrap;
    }

    @media (max-width: 768px) {
      .page-header {
        flex-direction: column;
        align-items: stretch;
      }

      .page-header .btn {
        width: 100%;
      }
    }
  `]
})
export class ProductListComponent implements OnInit {
  products: Product[] = [];
  loading = false;
  error = '';

  constructor(private productService: ProductService) {}

  ngOnInit(): void {
    this.loadProducts();
  }

  loadProducts(): void {
    this.loading = true;
    this.error = '';
    this.productService.getAll().subscribe({
      next: (data) => {
        this.products = data;
        this.loading = false;
      },
      error: (err) => {
        console.error('Erro ao carregar produtos:', err);
        this.error = 'Erro ao carregar produtos. Tente novamente.';
        this.loading = false;
      }
    });
  }

  deleteProduct(id: string): void {
    if (confirm('Tem certeza que deseja excluir este produto?')) {
      this.productService.delete(id).subscribe({
        next: () => this.loadProducts(),
        error: (err) => console.error('Erro ao excluir produto:', err)
      });
    }
  }
}
