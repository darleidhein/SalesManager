import { Component, OnInit } from '@angular/core';
import { CommonModule } from '@angular/common';
import { CustomerService } from '../../core/services/customer.service';
import { ProductService } from '../../core/services/product.service';
import { SaleService } from '../../core/services/sale.service';

@Component({
  selector: 'app-dashboard',
  standalone: true,
  imports: [CommonModule],
  template: `
    <div class="dashboard">
      <h1>Dashboard</h1>
      
      <div class="stats-grid">
        <div class="stat-card">
          <h3>Total de Clientes</h3>
          <p class="stat-value">{{ totalCustomers }}</p>
        </div>
        <div class="stat-card">
          <h3>Total de Produtos</h3>
          <p class="stat-value">{{ totalProducts }}</p>
        </div>
        <div class="stat-card">
          <h3>Produtos com Estoque Baixo</h3>
          <p class="stat-value warning">{{ lowStockProducts }}</p>
        </div>
        <div class="stat-card">
          <h3>Vendas Hoje</h3>
          <p class="stat-value">{{ todaySales }}</p>
        </div>
      </div>

      <div class="dashboard-section">
        <h2>Produtos com Estoque Baixo</h2>
        <div class="card">
          <table class="table" *ngIf="lowStockProductsList.length > 0">
            <thead>
              <tr>
                <th>Produto</th>
                <th>Estoque Atual</th>
                <th>Estoque Mínimo</th>
              </tr>
            </thead>
            <tbody>
              <tr *ngFor="let product of lowStockProductsList">
                <td>{{ product.name }}</td>
                <td>{{ product.stockQuantity }}</td>
                <td>{{ product.minStockLevel || 'N/A' }}</td>
              </tr>
            </tbody>
          </table>
          <p *ngIf="lowStockProductsList.length === 0" class="empty-message">Nenhum produto com estoque baixo.</p>
        </div>
      </div>
    </div>
  `,
  styles: [`
    .dashboard {
      max-width: 1400px;
      margin: 0 auto;
    }

    .dashboard h1 {
      font-size: 32px;
      font-weight: 700;
      margin-bottom: 32px;
      color: var(--text-primary);
    }

    .stats-grid {
      display: grid;
      grid-template-columns: repeat(auto-fit, minmax(240px, 1fr));
      gap: 20px;
      margin-bottom: 32px;
    }

    .stat-card {
      background: var(--bg-card);
      padding: 24px;
      border-radius: var(--radius-lg);
      box-shadow: var(--shadow-sm);
      border: 1px solid var(--border);
      transition: var(--transition);
      position: relative;
      overflow: hidden;
    }

    .stat-card::before {
      content: '';
      position: absolute;
      top: 0;
      left: 0;
      right: 0;
      height: 3px;
      background: var(--primary);
    }

    .stat-card:hover {
      box-shadow: var(--shadow-md);
      border-color: var(--border-light);
      transform: translateY(-2px);
    }

    .stat-card h3 {
      margin: 0 0 12px 0;
      color: var(--text-muted);
      font-size: 12px;
      font-weight: 600;
      text-transform: uppercase;
      letter-spacing: 0.5px;
    }

    .stat-value {
      font-size: 36px;
      font-weight: 700;
      color: var(--text-primary);
      margin: 0;
      line-height: 1;
    }

    .stat-value.warning {
      color: var(--warning);
    }

    .dashboard-section {
      margin-top: 32px;
    }

    .dashboard-section h2 {
      margin-bottom: 16px;
      font-size: 20px;
      font-weight: 600;
      color: var(--text-primary);
    }

    .empty-message {
      margin-top: 20px;
      padding-top: 16px;
      color: var(--text-muted);
      text-align: center;
    }
  `]
})
export class DashboardComponent implements OnInit {
  totalCustomers = 0;
  totalProducts = 0;
  lowStockProducts = 0;
  todaySales = 0;
  lowStockProductsList: any[] = [];

  constructor(
    private customerService: CustomerService,
    private productService: ProductService,
    private saleService: SaleService
  ) {}

  ngOnInit(): void {
    this.loadStats();
  }

  loadStats(): void {
    this.customerService.getAll().subscribe(customers => {
      this.totalCustomers = customers.length;
    });

    this.productService.getAll().subscribe(products => {
      this.totalProducts = products.length;
    });

    this.productService.getLowStock().subscribe(products => {
      this.lowStockProducts = products.length;
      this.lowStockProductsList = products;
    });

    const today = new Date().toISOString().split('T')[0];
    this.saleService.getByDateRange(today, today).subscribe(sales => {
      this.todaySales = sales.length;
    });
  }
}
