import { Component, OnInit } from '@angular/core';
import { CommonModule } from '@angular/common';
import { RouterModule } from '@angular/router';
import { SaleService } from '../../../core/services/sale.service';
import { Sale } from '../../../core/models/sale.model';

@Component({
  selector: 'app-sale-list',
  standalone: true,
  imports: [CommonModule, RouterModule],
  template: `
    <div class="sale-list">
      <div class="page-header">
        <h1>Vendas</h1>
        <a routerLink="/sales/new" class="btn btn-primary">Nova Venda</a>
      </div>

      <div class="alert alert-danger" *ngIf="error">{{ error }}</div>

      <div class="card">
        <div *ngIf="loading" class="text-center" style="padding: 40px;">
          <div class="spinner"></div>
          <p style="margin-top: 16px; color: var(--text-muted);">Carregando vendas...</p>
        </div>
        
        <div *ngIf="!loading">
          <table class="table">
            <thead>
              <tr>
                <th>Data</th>
                <th>Cliente</th>
                <th>Total</th>
                <th>Status</th>
                <th>Ações</th>
              </tr>
            </thead>
            <tbody>
              <tr *ngFor="let sale of sales">
                <td>{{ sale.saleDate | date:'dd/MM/yyyy HH:mm' }}</td>
                <td>{{ sale.customer?.name || '-' }}</td>
                <td>R$ {{ sale.totalAmount.toFixed(2) }}</td>
                <td>
                  <span [class]="getStatusClass(sale.status)">
                    {{ sale.status }}
                  </span>
                </td>
                <td>
                  <div class="action-buttons">
                    <a [routerLink]="['/sales', sale.id]" class="btn btn-secondary btn-sm">Ver</a>
                  </div>
                </td>
              </tr>
            </tbody>
          </table>
          <p *ngIf="sales.length === 0 && !loading" class="text-center empty-message">Nenhuma venda encontrada.</p>
        </div>
      </div>
    </div>
  `,
  styles: [`
    .sale-list h1 {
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

    .badge {
      padding: 4px 10px;
      border-radius: 12px;
      font-size: 11px;
      font-weight: 600;
      text-transform: uppercase;
      letter-spacing: 0.3px;
      border: 1px solid;
    }

    .badge-completed {
      background: rgba(5, 150, 105, 0.15);
      color: #6ee7b7;
      border-color: rgba(5, 150, 105, 0.3);
    }

    .badge-pending {
      background: rgba(217, 119, 6, 0.15);
      color: #fcd34d;
      border-color: rgba(217, 119, 6, 0.3);
    }

    .empty-message {
      margin-top: 20px;
      padding-top: 16px;
      color: var(--text-muted);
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
export class SaleListComponent implements OnInit {
  sales: Sale[] = [];
  loading = false;
  error = '';

  constructor(private saleService: SaleService) {}

  ngOnInit(): void {
    this.loadSales();
  }

  loadSales(): void {
    this.loading = true;
    this.error = '';
    this.saleService.getAll().subscribe({
      next: (data) => {
        this.sales = data;
        this.loading = false;
      },
      error: (err) => {
        console.error('Erro ao carregar vendas:', err);
        this.error = 'Erro ao carregar vendas. Tente novamente.';
        this.loading = false;
      }
    });
  }

  getStatusClass(status: string): string {
    return status === 'Completed' ? 'badge badge-completed' : 'badge badge-pending';
  }
}
