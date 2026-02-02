import { Component } from '@angular/core';
import { RouterOutlet } from '@angular/router';
import { CommonModule } from '@angular/common';
import { HeaderComponent } from './shared/components/header/header.component';
import { SidebarComponent } from './shared/components/sidebar/sidebar.component';

@Component({
  selector: 'app-root',
  standalone: true,
  imports: [CommonModule, RouterOutlet, HeaderComponent, SidebarComponent],
  template: `
    <div class="app-container">
      <app-header></app-header>
      <div class="main-content">
        <app-sidebar></app-sidebar>
        <main class="content-area">
          <router-outlet></router-outlet>
        </main>
      </div>
    </div>
  `,
  styles: [`
    .app-container {
      display: flex;
      flex-direction: column;
      min-height: 100vh;
    }

    .main-content {
      display: flex;
      flex: 1;
      gap: 0;
    }

    .content-area {
      flex: 1;
      padding: 32px;
      padding-top: 40px;
      min-height: calc(100vh - 70px);
      background: transparent;
      overflow-x: auto;
    }

    @media (max-width: 1024px) {
      .content-area {
        padding: 24px;
        padding-top: 32px;
      }
    }

    @media (max-width: 768px) {
      .content-area {
        padding: 16px;
        padding-top: 24px;
      }
    }
  `]
})
export class AppComponent {
  title = 'Sales Manager';
}
