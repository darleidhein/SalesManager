import { Component, OnInit } from '@angular/core';
import { CommonModule } from '@angular/common';
import { FormsModule } from '@angular/forms';
import { ActivatedRoute, Router } from '@angular/router';
import { ProductService } from '../../../core/services/product.service';
import { CreateProductDto, UpdateProductDto, Product } from '../../../core/models/product.model';

@Component({
  selector: 'app-product-form',
  standalone: true,
  imports: [CommonModule, FormsModule],
  template: `
    <div class="product-form">
      <h1>{{ isEditMode ? 'Editar Produto' : 'Novo Produto' }}</h1>

      <div class="card">
        <form (ngSubmit)="onSubmit()">
          <div class="form-group">
            <label>Nome *</label>
            <input type="text" [(ngModel)]="product.name" name="name" required>
          </div>

          <div class="form-group">
            <label>Descrição</label>
            <textarea [(ngModel)]="product.description" name="description" rows="3" placeholder="Descreva o produto..."></textarea>
          </div>

          <div class="form-row">
            <div class="form-group">
              <label>Preço *</label>
              <input type="number" [(ngModel)]="product.price" name="price" step="0.01" min="0" required placeholder="0.00">
            </div>

            <div class="form-group">
              <label>Quantidade em Estoque *</label>
              <input type="number" [(ngModel)]="product.stockQuantity" name="stockQuantity" min="0" required>
            </div>

            <div class="form-group">
              <label>Estoque Mínimo</label>
              <input type="number" [(ngModel)]="product.minStockLevel" name="minStockLevel" step="0.01" min="0">
            </div>
          </div>

          <div class="form-row">
            <div class="form-group">
              <label>Categoria</label>
              <input type="text" [(ngModel)]="product.category" name="category" placeholder="Ex: Eletrônicos">
            </div>

            <div class="form-group">
              <label>Marca</label>
              <input type="text" [(ngModel)]="product.brand" name="brand" placeholder="Ex: Samsung">
            </div>

            <div class="form-group">
              <label>SKU</label>
              <input type="text" [(ngModel)]="product.sku" name="sku" placeholder="Código do produto">
            </div>
          </div>

          <div class="form-group" *ngIf="isEditMode">
            <label>
              <input type="checkbox" [(ngModel)]="isActive" name="isActive">
              Produto Ativo
            </label>
          </div>

          <div class="alert alert-danger" *ngIf="error">{{ error }}</div>
          <div class="alert alert-success" *ngIf="success">{{ success }}</div>

          <div class="form-actions">
            <button type="submit" class="btn btn-primary">Salvar</button>
            <button type="button" class="btn btn-secondary" (click)="cancel()">Cancelar</button>
          </div>
        </form>
      </div>
    </div>
  `,
  styles: [`
    .product-form h1 {
      font-size: 28px;
      font-weight: 700;
      margin-bottom: 24px;
      color: var(--text-primary);
    }

    .form-actions {
      display: flex;
      gap: 12px;
      margin-top: 24px;
      padding-top: 24px;
      border-top: 1px solid var(--border);
    }
  `]
})
export class ProductFormComponent implements OnInit {
  product: CreateProductDto | UpdateProductDto = {
    name: '',
    description: '',
    price: 0,
    stockQuantity: 0,
    category: '',
    brand: '',
    sku: '',
    minStockLevel: 0
  };
  isActive = true; // Propriedade separada para o checkbox
  isEditMode = false;
  productId = '';
  error = '';
  success = '';

  constructor(
    private productService: ProductService,
    private route: ActivatedRoute,
    private router: Router
  ) {}

  ngOnInit(): void {
    this.productId = this.route.snapshot.paramMap.get('id') || '';
    this.isEditMode = !!this.productId;

    if (this.isEditMode) {
      this.loadProduct();
    }
  }

  loadProduct(): void {
    this.productService.getById(this.productId).subscribe({
      next: (data) => {
        this.product = {
          name: data.name,
          description: data.description,
          price: data.price,
          stockQuantity: data.stockQuantity,
          category: data.category,
          brand: data.brand,
          sku: data.sku,
          minStockLevel: data.minStockLevel
        };
        this.isActive = data.isActive;
      },
      error: (err) => {
        this.error = 'Erro ao carregar produto';
        console.error(err);
      }
    });
  }

  onSubmit(): void {
    this.error = '';
    this.success = '';

    if (this.isEditMode) {
      const updateDto: UpdateProductDto = {
        ...this.product,
        isActive: this.isActive
      };
      this.productService.update(this.productId, updateDto).subscribe({
        next: () => {
          this.success = 'Produto atualizado com sucesso!';
          setTimeout(() => this.router.navigate(['/products']), 1500);
        },
        error: (err) => {
          this.error = err.error?.mensagem || 'Erro ao atualizar produto';
        }
      });
    } else {
      this.productService.create(this.product as CreateProductDto).subscribe({
        next: () => {
          this.success = 'Produto criado com sucesso!';
          setTimeout(() => this.router.navigate(['/products']), 1500);
        },
        error: (err) => {
          this.error = err.error?.mensagem || 'Erro ao criar produto';
        }
      });
    }
  }

  cancel(): void {
    this.router.navigate(['/products']);
  }
}
