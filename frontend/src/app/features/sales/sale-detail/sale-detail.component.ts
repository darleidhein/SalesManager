import { Component, OnInit } from '@angular/core';
import { CommonModule } from '@angular/common';
import { ActivatedRoute } from '@angular/router';
import { SaleService } from '../../../core/services/sale.service';
import { Sale } from '../../../core/models/sale.model';

@Component({
  selector: 'app-sale-detail',
  standalone: true,
  imports: [CommonModule],
  template: `
    <div class="sale-detail">
      <h1>Detalhes da Venda</h1>

      <div class="card" *ngIf="sale">
        <h2>Informações Gerais</h2>
        <p><strong>Data:</strong> {{ sale.saleDate | date:'dd/MM/yyyy HH:mm' }}</p>
        <p><strong>Cliente:</strong> {{ sale.customer?.name || '-' }}</p>
        <p><strong>Vendedor:</strong> {{ sale.user?.fullName || '-' }}</p>
        <p><strong>Total:</strong> R$ {{ sale.totalAmount.toFixed(2) }}</p>
        <p><strong>Status:</strong> {{ sale.status }}</p>
        <p><strong>Método de Pagamento:</strong> {{ sale.paymentMethod }}</p>
        <p *ngIf="sale.notes"><strong>Observações:</strong> {{ sale.notes }}</p>

        <h3>Itens da Venda</h3>
        <table class="table">
          <thead>
            <tr>
              <th>Produto</th>
              <th>Quantidade</th>
              <th>Preço Unitário</th>
              <th>Desconto</th>
              <th>Total</th>
            </tr>
          </thead>
          <tbody>
            <tr *ngFor="let item of sale.saleItems">
              <td>{{ item.product?.name || '-' }}</td>
              <td>{{ item.quantity }}</td>
              <td>R$ {{ item.unitPrice.toFixed(2) }}</td>
              <td>R$ {{ (item.discountAmount || 0).toFixed(2) }}</td>
              <td>R$ {{ item.totalPrice.toFixed(2) }}</td>
            </tr>
          </tbody>
        </table>
      </div>
    </div>
  `
})
export class SaleDetailComponent implements OnInit {
  sale: Sale | null = null;

  constructor(
    private saleService: SaleService,
    private route: ActivatedRoute
  ) {}

  ngOnInit(): void {
    const id = this.route.snapshot.paramMap.get('id');
    if (id) {
      this.loadSale(id);
    }
  }

  loadSale(id: string): void {
    this.saleService.getById(id).subscribe({
      next: (data) => this.sale = data,
      error: (err) => console.error('Erro ao carregar venda:', err)
    });
  }
}
