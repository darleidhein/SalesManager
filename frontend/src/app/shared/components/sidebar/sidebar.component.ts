import { Component } from '@angular/core';
import { CommonModule } from '@angular/common';
import { RouterModule } from '@angular/router';
import { AuthService } from '../../../core/services/auth.service';

@Component({
  selector: 'app-sidebar',
  standalone: true,
  imports: [CommonModule, RouterModule],
  template: `
    <aside class="sidebar" *ngIf="authService.isAuthenticated()">
      <nav class="sidebar-nav">
        <a routerLink="/dashboard" routerLinkActive="active" class="nav-item">
          <span>📊</span> Dashboard
        </a>
        <a routerLink="/customers" routerLinkActive="active" class="nav-item">
          <span>👥</span> Clientes
        </a>
        <a routerLink="/products" routerLinkActive="active" class="nav-item">
          <span>📦</span> Produtos
        </a>
        <a routerLink="/sales" routerLinkActive="active" class="nav-item">
          <span>💰</span> Vendas
        </a>
        <a routerLink="/users" routerLinkActive="active" class="nav-item" *ngIf="authService.isAdmin()">
          <span>👤</span> Usuários
        </a>
      </nav>
    </aside>
  `,
  styles: [`
    .sidebar {
      width: 260px;
      background: var(--bg-secondary);
      min-height: calc(100vh - 70px);
      padding: 20px 0;
      border-right: 1px solid var(--border);
    }

    .sidebar-nav {
      display: flex;
      flex-direction: column;
      gap: 4px;
      padding: 0 12px;
    }

    .nav-item {
      display: flex;
      align-items: center;
      gap: 12px;
      padding: 12px 16px;
      color: var(--text-secondary);
      text-decoration: none;
      transition: var(--transition);
      border-radius: var(--radius-md);
      font-weight: 500;
      font-size: 14px;
      position: relative;
    }

    .nav-item:hover {
      background: var(--bg-hover);
      color: var(--text-primary);
    }

    .nav-item.active {
      background: var(--bg-tertiary);
      color: var(--text-primary);
      font-weight: 600;
    }

    .nav-item.active::before {
      content: '';
      position: absolute;
      left: 0;
      top: 50%;
      transform: translateY(-50%);
      width: 3px;
      height: 20px;
      background: var(--primary);
      border-radius: 0 3px 3px 0;
    }

    .nav-item span:first-child {
      font-size: 18px;
      width: 24px;
      text-align: center;
      display: inline-flex;
      align-items: center;
      justify-content: center;
    }

    @media (max-width: 1024px) {
      .sidebar {
        width: 240px;
      }
    }

    @media (max-width: 768px) {
      .sidebar {
        width: 100%;
        min-height: auto;
        border-right: none;
        border-bottom: 1px solid var(--border);
      }

      .sidebar-nav {
        flex-direction: row;
        overflow-x: auto;
        padding: 0 12px;
      }

      .nav-item {
        white-space: nowrap;
        padding: 10px 14px;
      }
    }
  `]
})
export class SidebarComponent {
  constructor(public authService: AuthService) {}
}
