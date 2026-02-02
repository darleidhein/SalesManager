import { Component } from '@angular/core';
import { CommonModule } from '@angular/common';
import { Router } from '@angular/router';
import { AuthService } from '../../../core/services/auth.service';

@Component({
  selector: 'app-header',
  standalone: true,
  imports: [CommonModule],
  template: `
    <header class="header">
      <div class="container">
        <div class="header-content">
          <h1 class="logo">Sales Manager</h1>
          <div class="user-info" *ngIf="authService.getUser()">
            <span>{{ authService.getUser()?.fullName }}</span>
            <span class="role-badge">{{ authService.getUser()?.role }}</span>
            <button class="btn btn-secondary" (click)="logout()">Sair</button>
          </div>
        </div>
      </div>
    </header>
  `,
  styles: [`
    .header {
      background: var(--bg-secondary);
      color: var(--text-primary);
      padding: 16px 0;
      box-shadow: var(--shadow-sm);
      border-bottom: 1px solid var(--border);
      position: sticky;
      top: 0;
      z-index: 100;
    }

    .container {
      max-width: 100%;
      padding: 0;
    }

    .header-content {
      display: flex;
      justify-content: space-between;
      align-items: center;
      width: 100%;
      padding: 0;
    }

    .logo {
      font-size: 26px;
      font-weight: 700;
      margin: 0;
      color: var(--text-primary);
      letter-spacing: -0.3px;
      padding-left: 24px;
      margin-left: 0;
    }

    .user-info {
      display: flex;
      align-items: center;
      gap: 12px;
      padding-right: 24px;
      margin-right: 0;
    }

    .user-info span:first-child {
      font-weight: 500;
      color: var(--text-secondary);
      font-size: 14px;
    }

    .role-badge {
      background: var(--bg-tertiary);
      color: var(--text-primary);
      padding: 4px 12px;
      border-radius: 12px;
      font-size: 11px;
      font-weight: 600;
      text-transform: uppercase;
      letter-spacing: 0.3px;
      border: 1px solid var(--border);
    }

    @media (max-width: 768px) {
      .header-content {
        flex-direction: column;
        gap: 12px;
        padding: 0 20px;
      }

      .user-info {
        flex-wrap: wrap;
        justify-content: center;
      }
    }
  `]
})
export class HeaderComponent {
  constructor(
    public authService: AuthService,
    private router: Router
  ) {}

  logout(): void {
    this.authService.logout();
    this.router.navigate(['/login']);
  }
}
