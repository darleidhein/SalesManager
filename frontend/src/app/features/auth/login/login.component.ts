import { Component } from '@angular/core';
import { CommonModule } from '@angular/common';
import { FormsModule } from '@angular/forms';
import { Router } from '@angular/router';
import { AuthService } from '../../../core/services/auth.service';
import { LoginDto } from '../../../core/models/user.model';

@Component({
  selector: 'app-login',
  standalone: true,
  imports: [CommonModule, FormsModule],
  template: `
    <div class="login-container">
      <div class="login-card">
        <h2>Sales Manager</h2>
        <p class="subtitle">Faça login para continuar</p>
        
        <form (ngSubmit)="onSubmit()" *ngIf="!loading">
          <div class="form-group">
            <label>Usuário</label>
            <input 
              type="text" 
              [(ngModel)]="credentials.username" 
              name="username"
              required
              placeholder="Digite seu usuário">
          </div>

          <div class="form-group">
            <label>Senha</label>
            <input 
              type="password" 
              [(ngModel)]="credentials.password" 
              name="password"
              required
              placeholder="Digite sua senha">
          </div>

          <div class="alert alert-danger" *ngIf="error">
            {{ error }}
          </div>

          <button type="submit" class="btn btn-primary" style="width: 100%;">
            Entrar
          </button>
        </form>

        <div *ngIf="loading" class="text-center">
          <p>Carregando...</p>
        </div>
      </div>
    </div>
  `,
  styles: [`
    .login-container {
      display: flex;
      justify-content: center;
      align-items: center;
      min-height: 100vh;
      padding: 20px;
    }

    .login-card {
      background: var(--bg-card);
      padding: 40px;
      border-radius: var(--radius-xl);
      box-shadow: var(--shadow-2xl);
      width: 100%;
      max-width: 420px;
      border: 1px solid var(--border);
      animation: slideUp 0.4s ease-out;
    }

    @keyframes slideUp {
      from {
        opacity: 0;
        transform: translateY(20px);
      }
      to {
        opacity: 1;
        transform: translateY(0);
      }
    }

    .login-card h2 {
      text-align: center;
      margin-bottom: 8px;
      color: var(--text-primary);
      font-size: 28px;
      font-weight: 700;
    }

    .subtitle {
      text-align: center;
      color: var(--text-muted);
      margin-bottom: 32px;
      font-size: 14px;
    }
  `]
})
export class LoginComponent {
  credentials: LoginDto = {
    username: '',
    password: ''
  };
  loading = false;
  error = '';

  constructor(
    private authService: AuthService,
    private router: Router
  ) {
    if (this.authService.isAuthenticated()) {
      this.router.navigate(['/dashboard']);
    }
  }

  onSubmit(): void {
    this.loading = true;
    this.error = '';

    this.authService.login(this.credentials).subscribe({
      next: () => {
        this.router.navigate(['/dashboard']);
      },
      error: (err) => {
        this.error = err.error?.mensagem || 'Erro ao fazer login. Verifique suas credenciais.';
        this.loading = false;
      }
    });
  }
}
