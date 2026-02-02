import { Component, OnInit } from '@angular/core';
import { CommonModule } from '@angular/common';
import { FormsModule } from '@angular/forms';
import { ActivatedRoute, Router } from '@angular/router';
import { CustomerService } from '../../../core/services/customer.service';
import { CreateCustomerDto, UpdateCustomerDto, Customer } from '../../../core/models/customer.model';

@Component({
  selector: 'app-customer-form',
  standalone: true,
  imports: [CommonModule, FormsModule],
  template: `
    <div class="customer-form">
      <h1>{{ isEditMode ? 'Editar Cliente' : 'Novo Cliente' }}</h1>

      <div class="card">
        <form (ngSubmit)="onSubmit()">
          <div class="form-row">
            <div class="form-group">
              <label>Nome *</label>
              <input type="text" [(ngModel)]="customer.name" name="name" required>
            </div>

            <div class="form-group">
              <label>Email *</label>
              <input type="email" [(ngModel)]="customer.email" name="email" required>
            </div>
          </div>

          <div class="form-row">
            <div class="form-group">
              <label>Telefone *</label>
              <input type="text" [(ngModel)]="customer.phone" name="phone" required>
            </div>

            <div class="form-group">
              <label>CEP</label>
              <input type="text" [(ngModel)]="customer.zipCode" name="zipCode">
            </div>
          </div>

          <div class="form-group">
            <label>Endereço *</label>
            <input type="text" [(ngModel)]="customer.address" name="address" required>
          </div>

          <div class="form-row">
            <div class="form-group">
              <label>Cidade</label>
              <input type="text" [(ngModel)]="customer.city" name="city">
            </div>

            <div class="form-group">
              <label>Estado</label>
              <input type="text" [(ngModel)]="customer.state" name="state" maxlength="2" placeholder="Ex: SP">
            </div>

            <div class="form-group">
              <label>País</label>
              <input type="text" [(ngModel)]="customer.country" name="country" placeholder="Ex: Brasil">
            </div>
          </div>

          <div class="form-group" *ngIf="isEditMode">
            <label>
              <input type="checkbox" [(ngModel)]="isActive" name="isActive">
              Cliente Ativo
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
    .customer-form h1 {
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
export class CustomerFormComponent implements OnInit {
  customer: CreateCustomerDto | UpdateCustomerDto = {
    name: '',
    email: '',
    phone: '',
    address: '',
    city: '',
    state: '',
    zipCode: '',
    country: ''
  };
  isActive = true; // Propriedade separada para o checkbox
  isEditMode = false;
  customerId = '';
  error = '';
  success = '';

  constructor(
    private customerService: CustomerService,
    private route: ActivatedRoute,
    private router: Router
  ) {}

  ngOnInit(): void {
    this.customerId = this.route.snapshot.paramMap.get('id') || '';
    this.isEditMode = !!this.customerId;

    if (this.isEditMode) {
      this.loadCustomer();
    }
  }

  loadCustomer(): void {
    this.customerService.getById(this.customerId).subscribe({
      next: (data) => {
        this.customer = {
          name: data.name,
          email: data.email,
          phone: data.phone,
          address: data.address,
          city: data.city,
          state: data.state,
          zipCode: data.zipCode,
          country: data.country
        };
        this.isActive = data.isActive;
      },
      error: (err) => {
        this.error = 'Erro ao carregar cliente';
        console.error(err);
      }
    });
  }

  onSubmit(): void {
    this.error = '';
    this.success = '';

    if (this.isEditMode) {
      const updateDto: UpdateCustomerDto = {
        ...this.customer,
        isActive: this.isActive
      };
      this.customerService.update(this.customerId, updateDto).subscribe({
        next: () => {
          this.success = 'Cliente atualizado com sucesso!';
          setTimeout(() => this.router.navigate(['/customers']), 1500);
        },
        error: (err) => {
          this.error = err.error?.mensagem || 'Erro ao atualizar cliente';
        }
      });
    } else {
      this.customerService.create(this.customer as CreateCustomerDto).subscribe({
        next: () => {
          this.success = 'Cliente criado com sucesso!';
          setTimeout(() => this.router.navigate(['/customers']), 1500);
        },
        error: (err) => {
          this.error = err.error?.mensagem || 'Erro ao criar cliente';
        }
      });
    }
  }

  cancel(): void {
    this.router.navigate(['/customers']);
  }
}
