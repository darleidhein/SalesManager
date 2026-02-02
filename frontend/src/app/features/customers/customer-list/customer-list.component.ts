import { Component, OnInit } from '@angular/core';
import { CommonModule } from '@angular/common';
import { RouterModule } from '@angular/router';
import { CustomerService } from '../../../core/services/customer.service';
import { Customer } from '../../../core/models/customer.model';

@Component({
  selector: 'app-customer-list',
  standalone: true,
  imports: [CommonModule, RouterModule],
  template: `
    <div class="customer-list">
      <div class="page-header">
        <h1>Clientes</h1>
        <a routerLink="/customers/new" class="btn btn-primary">Novo Cliente</a>
      </div>

      <div class="alert alert-danger" *ngIf="error">{{ error }}</div>

      <div class="card">
        <div *ngIf="loading" class="text-center" style="padding: 40px;">
          <div class="spinner"></div>
          <p style="margin-top: 16px; color: var(--text-muted);">Carregando clientes...</p>
        </div>
        
        <div *ngIf="!loading">
          <table class="table">
            <thead>
              <tr>
                <th>Nome</th>
                <th>Email</th>
                <th>Telefone</th>
                <th>Cidade</th>
                <th>Status</th>
                <th>Ações</th>
              </tr>
            </thead>
            <tbody>
              <tr *ngFor="let customer of customers">
                <td>{{ customer.name }}</td>
                <td>{{ customer.email }}</td>
                <td>{{ customer.phone }}</td>
                <td>{{ customer.city || '-' }}</td>
                <td>
                  <span [class]="customer.isActive ? 'badge-success' : 'badge-danger'">
                    {{ customer.isActive ? 'Ativo' : 'Inativo' }}
                  </span>
                </td>
                <td>
                  <div class="action-buttons">
                    <a [routerLink]="['/customers', customer.id, 'edit']" class="btn btn-secondary btn-sm">Editar</a>
                    <button class="btn btn-danger btn-sm" (click)="deleteCustomer(customer.id)">Excluir</button>
                  </div>
                </td>
              </tr>
            </tbody>
          </table>
          <p *ngIf="customers.length === 0 && !loading" class="text-center empty-message">Nenhum cliente encontrado.</p>
        </div>
      </div>
    </div>
  `,
  styles: [`
    .empty-message {
      margin-top: 20px;
      padding-top: 16px;
      color: var(--text-muted);
    }
    .customer-list h1 {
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

    .badge-success {
      background: rgba(5, 150, 105, 0.15);
      color: #6ee7b7;
      padding: 4px 10px;
      border-radius: 12px;
      font-size: 11px;
      font-weight: 600;
      text-transform: uppercase;
      letter-spacing: 0.3px;
      border: 1px solid rgba(5, 150, 105, 0.3);
    }

    .badge-danger {
      background: rgba(220, 38, 38, 0.15);
      color: #fca5a5;
      padding: 4px 10px;
      border-radius: 12px;
      font-size: 11px;
      font-weight: 600;
      text-transform: uppercase;
      letter-spacing: 0.3px;
      border: 1px solid rgba(220, 38, 38, 0.3);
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
      width: 20%;
    }

    .table th:nth-child(3),
    .table td:nth-child(3) {
      width: 15%;
    }

    .table th:nth-child(4),
    .table td:nth-child(4) {
      width: 12%;
    }

    .table th:nth-child(5),
    .table td:nth-child(5) {
      width: 10%;
    }

    .table th:nth-child(6),
    .table td:nth-child(6) {
      width: 23%;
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
export class CustomerListComponent implements OnInit {
  customers: Customer[] = [];
  loading = false;
  error = '';

  constructor(private customerService: CustomerService) {}

  ngOnInit(): void {
    this.loadCustomers();
  }

  loadCustomers(): void {
    this.loading = true;
    this.error = '';
    this.customerService.getAll().subscribe({
      next: (data) => {
        this.customers = data;
        this.loading = false;
      },
      error: (err) => {
        console.error('Erro ao carregar clientes:', err);
        this.error = 'Erro ao carregar clientes. Tente novamente.';
        this.loading = false;
      }
    });
  }

  deleteCustomer(id: string): void {
    if (confirm('Tem certeza que deseja excluir este cliente?')) {
      this.customerService.delete(id).subscribe({
        next: () => this.loadCustomers(),
        error: (err) => console.error('Erro ao excluir cliente:', err)
      });
    }
  }
}
