import { Component, OnInit } from '@angular/core';
import { CommonModule } from '@angular/common';
import { HttpClient } from '@angular/common/http';
import { API_CONFIG } from '../../../core/config/api.config';
import { User } from '../../../core/models/user.model';

@Component({
  selector: 'app-user-list',
  standalone: true,
  imports: [CommonModule],
  template: `
    <div class="user-list">
      <div class="page-header">
        <h1>Usuários</h1>
      </div>

      <div class="alert alert-danger" *ngIf="error">{{ error }}</div>

      <div class="card">
        <div *ngIf="loading" class="text-center" style="padding: 40px;">
          <div class="spinner"></div>
          <p style="margin-top: 16px; color: var(--text-muted);">Carregando usuários...</p>
        </div>
        
        <div *ngIf="!loading">
          <table class="table">
            <thead>
              <tr>
                <th>Nome</th>
                <th>Email</th>
                <th>Usuário</th>
                <th>Função</th>
                <th>Status</th>
              </tr>
            </thead>
            <tbody>
              <tr *ngFor="let user of users">
                <td>{{ user.fullName }}</td>
                <td>{{ user.email }}</td>
                <td>{{ user.username }}</td>
                <td>{{ user.role }}</td>
                <td>
                  <span [class]="user.isActive ? 'badge-success' : 'badge-danger'">
                    {{ user.isActive ? 'Ativo' : 'Inativo' }}
                  </span>
                </td>
              </tr>
            </tbody>
          </table>
          <p *ngIf="users.length === 0 && !loading" class="text-center empty-message">Nenhum usuário encontrado.</p>
        </div>
      </div>
    </div>
  `,
  styles: [`
    .user-list h1 {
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
      width: 25%;
    }

    .table th:nth-child(2),
    .table td:nth-child(2) {
      width: 25%;
    }

    .table th:nth-child(3),
    .table td:nth-child(3) {
      width: 15%;
    }

    .table th:nth-child(4),
    .table td:nth-child(4) {
      width: 15%;
    }

    .table th:nth-child(5),
    .table td:nth-child(5) {
      width: 20%;
    }
  `]
})
export class UserListComponent implements OnInit {
  users: User[] = [];
  loading = false;
  error = '';

  constructor(private http: HttpClient) {}

  ngOnInit(): void {
    this.loadUsers();
  }

  loadUsers(): void {
    this.loading = true;
    this.error = '';
    this.http.get<User[]>(`${API_CONFIG.baseUrl}${API_CONFIG.endpoints.users}`).subscribe({
      next: (data) => {
        this.users = data;
        this.loading = false;
      },
      error: (err) => {
        console.error('Erro ao carregar usuários:', err);
        this.error = 'Erro ao carregar usuários. Tente novamente.';
        this.loading = false;
      }
    });
  }
}
