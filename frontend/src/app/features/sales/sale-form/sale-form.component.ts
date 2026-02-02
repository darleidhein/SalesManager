import { Component, OnInit } from '@angular/core';
import { CommonModule } from '@angular/common';
import { FormsModule } from '@angular/forms';
import { Router } from '@angular/router';
import { SaleService } from '../../../core/services/sale.service';
import { CustomerService } from '../../../core/services/customer.service';
import { ProductService } from '../../../core/services/product.service';
import { AuthService } from '../../../core/services/auth.service';
import { CreateSaleDto, CreateSaleItemDto } from '../../../core/models/sale.model';
import { Customer } from '../../../core/models/customer.model';
import { Product } from '../../../core/models/product.model';

@Component({
  selector: 'app-sale-form',
  standalone: true,
  imports: [CommonModule, FormsModule],
  template: `
    <div class="sale-form">
      <h1>Nova Venda</h1>

      <div class="card">
        <form (ngSubmit)="onSubmit()">
          <div class="form-group">
            <label>Cliente *</label>
            <select [(ngModel)]="sale.customerId" name="customerId" required>
              <option value="">Selecione um cliente</option>
              <option *ngFor="let customer of customers" [value]="customer.id">
                {{ customer.name }}
              </option>
            </select>
          </div>

          <div class="form-group">
            <label>Método de Pagamento *</label>
            <select [(ngModel)]="sale.paymentMethod" name="paymentMethod" required>
              <option value="Dinheiro">Dinheiro</option>
              <option value="Cartão de Crédito">Cartão de Crédito</option>
              <option value="Cartão de Débito">Cartão de Débito</option>
              <option value="PIX">PIX</option>
            </select>
          </div>

          <div class="form-row">
            <div class="form-group">
              <label>Desconto</label>
              <input type="number" [(ngModel)]="sale.discountAmount" name="discountAmount" step="0.01" min="0" (input)="calculateTotal()" placeholder="0.00">
            </div>

            <div class="form-group">
              <label>Imposto</label>
              <input type="number" [(ngModel)]="sale.taxAmount" name="taxAmount" step="0.01" min="0" (input)="calculateTotal()" placeholder="0.00">
            </div>
          </div>

          <div class="form-group">
            <label>Observações</label>
            <textarea [(ngModel)]="sale.notes" name="notes" rows="3"></textarea>
          </div>

          <h3>Itens da Venda</h3>
          <div class="sale-items">
            <div class="items-header">
              <div class="header-product">Produto</div>
              <div class="header-quantity">Quantidade</div>
              <div class="header-discount">Desconto</div>
              <div class="header-actions"></div>
            </div>
            <div *ngIf="products.length === 0" class="no-products-message">
              <p>Nenhum produto disponível. Cadastre produtos antes de criar uma venda.</p>
            </div>
            <div class="sale-item" *ngFor="let item of saleItems; let i = index">
              <div class="item-product">
                <select [(ngModel)]="item.productId" [name]="'productId' + i" required (change)="calculateTotal()" [disabled]="products.length === 0">
                  <option value="">Selecione um produto</option>
                  <option *ngFor="let product of products; trackBy: trackByProductId" [value]="product.id">
                    {{ product.name }} - R$ {{ product.price.toFixed(2) }} (Estoque: {{ product.stockQuantity }})
                  </option>
                </select>
              </div>
              <div class="item-quantity">
                <input type="number" [(ngModel)]="item.quantity" [name]="'quantity' + i" min="1" required placeholder="1" (input)="calculateTotal()">
              </div>
              <div class="item-discount">
                <input type="number" [(ngModel)]="item.discountAmount" [name]="'discount' + i" step="0.01" min="0" placeholder="0.00" (input)="calculateTotal()">
              </div>
              <div class="item-actions">
                <button type="button" class="btn-remove" (click)="removeItem(i)" title="Remover item">
                  <span>✕</span>
                </button>
              </div>
            </div>
            <button type="button" class="btn-add-item" (click)="addItem()">
              <span class="icon-add">+</span>
              <span>Adicionar Item</span>
            </button>
          </div>

          <div class="sale-summary" *ngIf="saleItems.length > 0">
            <div class="summary-row">
              <span>Subtotal:</span>
              <strong>R$ {{ subtotal.toFixed(2) }}</strong>
            </div>
            <div class="summary-row">
              <span>Desconto:</span>
              <strong>R$ {{ totalDiscount.toFixed(2) }}</strong>
            </div>
            <div class="summary-row total">
              <span>Total:</span>
              <strong>R$ {{ total.toFixed(2) }}</strong>
            </div>
          </div>

          <div class="alert alert-danger" *ngIf="error">{{ error }}</div>
          <div class="alert alert-success" *ngIf="success">{{ success }}</div>

          <div class="form-actions">
            <button type="submit" class="btn btn-primary" [disabled]="loading">
              <span *ngIf="loading" class="spinner-sm" style="margin-right: 8px;"></span>
              <span>{{ loading ? 'Criando...' : 'Criar Venda' }}</span>
            </button>
            <button type="button" class="btn btn-secondary" (click)="cancel()" [disabled]="loading">Cancelar</button>
          </div>
        </form>
      </div>
    </div>
  `,
  styles: [`
    .sale-items {
      margin: 24px 0;
      background: var(--bg-card);
      border-radius: var(--radius-lg);
      border: 1px solid var(--border);
      overflow: hidden;
    }

    .items-header {
      display: grid;
      grid-template-columns: 2fr 140px 140px 60px;
      gap: 12px;
      padding: 12px 16px;
      background: var(--bg-secondary);
      border-bottom: 1px solid var(--border);
    }

    .header-product,
    .header-quantity,
    .header-discount {
      font-size: 11px;
      font-weight: 600;
      text-transform: uppercase;
      letter-spacing: 0.5px;
      color: var(--text-muted);
    }

    .sale-item {
      display: grid;
      grid-template-columns: 2fr 140px 140px 60px;
      gap: 12px;
      padding: 12px 16px;
      border-bottom: 1px solid var(--border);
      transition: var(--transition);
      align-items: center;
    }

    .sale-item:last-child {
      border-bottom: none;
    }

    .sale-item:hover {
      background: var(--bg-hover);
    }

    .item-product,
    .item-quantity,
    .item-discount {
      display: flex;
      align-items: center;
    }

    .item-actions {
      display: flex;
      align-items: center;
      justify-content: center;
    }

    .sale-item select,
    .sale-item input {
      width: 100%;
      min-width: 0;
      margin: 0;
      padding: 10px 14px;
      border: 1px solid var(--border);
      border-radius: var(--radius-md);
      font-size: 14px;
      transition: var(--transition);
      background: var(--bg-card);
      color: var(--text-primary);
      font-family: inherit;
    }

    .sale-item select {
      background-image: url("data:image/svg+xml,%3Csvg xmlns='http://www.w3.org/2000/svg' width='12' height='12' viewBox='0 0 12 12'%3E%3Cpath fill='%23cbd5e1' d='M6 9L1 4h10z'/%3E%3C/svg%3E");
      background-repeat: no-repeat;
      background-position: right 12px center;
      background-size: 12px;
      padding-right: 36px;
      appearance: none;
      cursor: pointer;
    }

    .sale-item select:hover {
      border-color: var(--border-light);
      background-color: var(--bg-secondary);
    }

    .sale-item select:focus {
      outline: none;
      border-color: var(--border-focus);
      box-shadow: 0 0 0 3px rgba(99, 102, 241, 0.1);
      background-color: var(--bg-secondary);
    }

    .sale-item input:hover {
      border-color: var(--border-light);
    }

    .sale-item input:focus {
      outline: none;
      border-color: var(--border-focus);
      box-shadow: 0 0 0 3px rgba(99, 102, 241, 0.1);
      background-color: var(--bg-secondary);
    }

    .sale-item input[type="number"] {
      text-align: left;
    }

    .sale-item input::placeholder {
      color: var(--text-muted);
    }

    .sale-item select:disabled {
      opacity: 0.5;
      cursor: not-allowed;
    }

    .no-products-message {
      padding: 20px;
      text-align: center;
      color: var(--text-muted);
      background: var(--bg-secondary);
      border-radius: var(--radius-md);
      margin: 16px 0;
    }

    .no-products-message p {
      margin: 0;
      font-size: 14px;
    }

    .btn-remove {
      width: 32px;
      height: 32px;
      padding: 0;
      border: none;
      background: var(--bg-tertiary);
      color: var(--text-secondary);
      border-radius: var(--radius-sm);
      cursor: pointer;
      display: flex;
      align-items: center;
      justify-content: center;
      transition: var(--transition);
      font-size: 18px;
      line-height: 1;
    }

    .btn-remove:hover {
      background: var(--danger);
      color: white;
      transform: scale(1.1);
    }

    .btn-add-item {
      width: 100%;
      padding: 12px 16px;
      margin: 0;
      border: 2px dashed var(--border);
      background: transparent;
      color: var(--text-secondary);
      border-radius: var(--radius-md);
      cursor: pointer;
      display: flex;
      align-items: center;
      justify-content: center;
      gap: 8px;
      font-size: 14px;
      font-weight: 500;
      transition: var(--transition);
    }

    .btn-add-item:hover {
      border-color: var(--primary);
      color: var(--primary);
      background: rgba(91, 33, 182, 0.05);
    }

    .icon-add {
      font-size: 20px;
      font-weight: 300;
      line-height: 1;
    }

    @media (max-width: 1024px) {
      .items-header,
      .sale-item {
        grid-template-columns: 1fr;
        gap: 12px;
      }

      .header-actions {
        display: none;
      }

      .item-actions {
        justify-content: flex-end;
      }
    }

    .sale-summary {
      margin-top: 24px;
      padding: 20px;
      background: var(--bg-secondary);
      border-radius: var(--radius-md);
      border: 1px solid var(--border);
    }

    .summary-row {
      display: flex;
      justify-content: space-between;
      align-items: center;
      padding: 8px 0;
      color: var(--text-secondary);
    }

    .summary-row.total {
      margin-top: 12px;
      padding-top: 12px;
      border-top: 2px solid var(--border);
      font-size: 18px;
      color: var(--text-primary);
    }

    .summary-row strong {
      color: var(--text-primary);
      font-weight: 600;
    }

    .sale-form h1 {
      font-size: 28px;
      font-weight: 700;
      margin-bottom: 24px;
      color: var(--text-primary);
    }

    .sale-form h3 {
      font-size: 18px;
      font-weight: 600;
      margin: 24px 0 16px 0;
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
export class SaleFormComponent implements OnInit {
  sale: CreateSaleDto = {
    customerId: '',
    userId: '',
    paymentMethod: '',
    saleItems: []
  };
  saleItems: CreateSaleItemDto[] = [];
  customers: Customer[] = [];
  products: Product[] = [];
  error = '';
  success = '';
  subtotal = 0;
  totalDiscount = 0;
  total = 0;
  loading = false;

  constructor(
    private saleService: SaleService,
    private customerService: CustomerService,
    private productService: ProductService,
    private authService: AuthService,
    private router: Router
  ) {}

  ngOnInit(): void {
    const user = this.authService.getUser();
    if (user) {
      this.sale.userId = user.id;
    }

    this.loadCustomers();
    this.loadProducts();
    this.addItem();
  }

  loadCustomers(): void {
    this.customerService.getActive().subscribe({
      next: (data) => this.customers = data,
      error: (err) => console.error('Erro ao carregar clientes:', err)
    });
  }

  loadProducts(): void {
    this.productService.getActive().subscribe({
      next: (data) => {
        console.log('Produtos ativos carregados:', data);
        console.log('Quantidade de produtos:', data?.length);
        if (data && data.length > 0) {
          // Normaliza os IDs para garantir que sejam strings
          this.products = data.map(p => ({
            ...p,
            id: String(p.id)
          }));
          console.log('Produtos normalizados:', this.products);
        } else {
          // Se não houver produtos ativos, carrega todos
          console.log('Nenhum produto ativo encontrado, carregando todos os produtos...');
          this.loadAllProducts();
        }
        this.calculateTotal();
      },
      error: (err) => {
        console.error('Erro ao carregar produtos ativos:', err);
        console.error('Detalhes do erro:', JSON.stringify(err));
        // Tenta carregar todos os produtos como fallback
        this.loadAllProducts();
      }
    });
  }

  loadAllProducts(): void {
    this.productService.getAll().subscribe({
      next: (data) => {
        console.log('Todos os produtos carregados:', data);
        console.log('Quantidade de produtos:', data?.length);
        // Normaliza os IDs para garantir que sejam strings
        this.products = (data || []).map(p => ({
          ...p,
          id: String(p.id)
        }));
        console.log('Produtos normalizados:', this.products);
        if (this.products.length === 0) {
          this.error = 'Nenhum produto cadastrado. Cadastre produtos antes de criar uma venda.';
        }
        this.calculateTotal();
      },
      error: (err) => {
        console.error('Erro ao carregar todos os produtos:', err);
        console.error('Detalhes do erro:', JSON.stringify(err));
        this.error = 'Erro ao carregar produtos. Verifique sua conexão e tente novamente.';
        this.products = [];
      }
    });
  }

  addItem(): void {
    this.saleItems.push({
      productId: '',
      quantity: 1,
      discountAmount: 0
    });
    this.calculateTotal();
  }

  removeItem(index: number): void {
    this.saleItems.splice(index, 1);
    this.calculateTotal();
  }

  calculateTotal(): void {
    this.subtotal = 0;
    this.totalDiscount = 0;

    this.saleItems.forEach(item => {
      const product = this.products.find(p => p.id === item.productId);
      if (product && item.quantity > 0) {
        const itemSubtotal = product.price * item.quantity;
        this.subtotal += itemSubtotal;
        this.totalDiscount += item.discountAmount || 0;
      }
    });

    this.total = this.subtotal - this.totalDiscount - (this.sale.discountAmount || 0) + (this.sale.taxAmount || 0);
  }

  onSubmit(): void {
    this.error = '';
    this.success = '';
    this.loading = true;

    this.sale.saleItems = this.saleItems.filter(item => item.productId && item.quantity > 0);

    if (this.sale.saleItems.length === 0) {
      this.error = 'Adicione pelo menos um item à venda';
      this.loading = false;
      return;
    }

    this.saleService.create(this.sale).subscribe({
      next: () => {
        this.success = 'Venda criada com sucesso!';
        this.loading = false;
        setTimeout(() => this.router.navigate(['/sales']), 1500);
      },
      error: (err) => {
        this.error = err.error?.mensagem || 'Erro ao criar venda';
        this.loading = false;
      }
    });
  }

  cancel(): void {
    this.router.navigate(['/sales']);
  }

  trackByProductId(index: number, product: Product): string {
    return product.id;
  }
}
