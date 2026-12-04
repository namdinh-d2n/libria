import { Component, DestroyRef, inject } from '@angular/core';
import { CommonModule } from '@angular/common';
import { RouterModule, Router, NavigationEnd } from '@angular/router';
import { takeUntilDestroyed } from '@angular/core/rxjs-interop';
import { filter } from 'rxjs';
import { AuthService } from './services/auth.service';
import { RagChatComponent } from './components/rag-chat/rag-chat.component';

const ROUTE_TITLES: Record<string, string> = {
  '/dashboard': 'Tổng quan',
  '/books': 'Danh mục sách',
  '/borrow-return': 'Mượn - Trả',
  '/readers': 'Độc giả & Thẻ',
  '/catalog': 'Tra cứu sách',
  '/my-loans': 'Lịch sử mượn',
};

const MANAGEMENT_ROUTES = ['/dashboard', '/books', '/borrow-return', '/readers'];

@Component({
  selector: 'app-root',
  standalone: true,
  imports: [CommonModule, RouterModule, RagChatComponent],
  templateUrl: './app.html',
  styleUrls: ['./app.scss']
})
export class App {
  isSidebarOpen = false;
  private destroyRef = inject(DestroyRef);

  constructor(
    public authService: AuthService,
    public router: Router
  ) {
    this.router.events
      .pipe(
        filter((event): event is NavigationEnd => event instanceof NavigationEnd),
        takeUntilDestroyed(this.destroyRef)
      )
      .subscribe(() => {
        this.isSidebarOpen = false;
      });
  }

  toggleSidebar(): void {
    this.isSidebarOpen = !this.isSidebarOpen;
  }

  closeSidebar(): void {
    this.isSidebarOpen = false;
  }

  get currentPageTitle(): string {
    const url = this.router.url.split('?')[0];
    return ROUTE_TITLES[url] || 'THPT Nguyễn Du';
  }

  switchRole(role: 'Admin' | 'Librarian' | 'Reader'): void {
    this.authService.switchDemoRole(role);
    const currentUrl = this.router.url.split('?')[0];
    if (role === 'Reader' && MANAGEMENT_ROUTES.includes(currentUrl)) {
      this.router.navigate(['/catalog']);
    }
  }

  isLoginPage(): boolean {
    return this.router.url.includes('/login');
  }

  logout(): void {
    this.authService.logout();
    this.router.navigate(['/login']);
  }
}
