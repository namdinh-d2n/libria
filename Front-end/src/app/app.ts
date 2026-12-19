import { Component, DestroyRef, inject, ChangeDetectorRef, OnInit } from '@angular/core';
import { CommonModule } from '@angular/common';
import { RouterModule, Router, NavigationEnd } from '@angular/router';
import { takeUntilDestroyed } from '@angular/core/rxjs-interop';
import { filter, interval } from 'rxjs';
import { AuthService } from './services/auth.service';
import { ApiService } from './services/api.service';
import { RagChatComponent } from './components/rag-chat/rag-chat.component';

export type UserRole = 'Admin' | 'Librarian' | 'Reader';

export interface AppNotification {
  id: number;
  title: string;
  message: string;
  type: 'warning' | 'info' | 'success';
  isRead: boolean;
  createdAt: string;
}

const ROUTE_TITLES: Record<string, string> = {
  '/dashboard': 'Tổng quan',
  '/books': 'Danh mục sách',
  '/borrow-return': 'Mượn - Trả',
  '/readers': 'Độc giả & Thẻ',
  '/catalog': 'Tra cứu sách',
  '/my-loans': 'Lịch sử mượn',
  '/monitoring': 'Giám sát hệ thống',
};

const MANAGEMENT_ROUTES = ['/dashboard', '/books', '/borrow-return', '/readers', '/monitoring'];

@Component({
  selector: 'app-root',
  standalone: true,
  imports: [CommonModule, RouterModule, RagChatComponent],
  templateUrl: './app.html',
  styleUrls: ['./app.scss']
})
export class App implements OnInit {
  isSidebarOpen = false;
  isNotificationsOpen = false;
  notifications: AppNotification[] = [];
  private destroyRef = inject(DestroyRef);

  constructor(
    public authService: AuthService,
    private apiService: ApiService,
    private cdr: ChangeDetectorRef,
    public router: Router
  ) {
    this.router.events
      .pipe(
        filter((event): event is NavigationEnd => event instanceof NavigationEnd),
        takeUntilDestroyed(this.destroyRef)
      )
      .subscribe(() => {
        this.isSidebarOpen = false;
        this.isNotificationsOpen = false;
      });
  }

  ngOnInit(): void {
    this.loadNotifications();
    interval(15000)
      .pipe(takeUntilDestroyed(this.destroyRef))
      .subscribe(() => this.loadNotifications());
  }

  loadNotifications(): void {
    const role = (this.authService.currentUser()?.role as UserRole) || 'Reader';
    this.apiService.getNotifications(role).subscribe((items) => {
      this.notifications = items;
      this.cdr.markForCheck();
    });
  }

  toggleSidebar(): void {
    this.isSidebarOpen = !this.isSidebarOpen;
  }

  closeSidebar(): void {
    this.isSidebarOpen = false;
  }

  get visibleNotifications(): AppNotification[] {
    return this.notifications;
  }

  get unreadCount(): number {
    return this.notifications.filter(n => !n.isRead).length;
  }

  toggleNotifications(): void {
    this.isNotificationsOpen = !this.isNotificationsOpen;
  }

  markAsRead(id: number): void {
    const item = this.notifications.find(n => n.id === id);
    if (item && !item.isRead) {
      item.isRead = true;
      this.apiService.markNotificationAsRead(id).subscribe();
      this.cdr.markForCheck();
    }
  }

  markAllAsRead(): void {
    const role = (this.authService.currentUser()?.role as UserRole) || 'Reader';
    this.notifications.forEach(n => n.isRead = true);
    this.apiService.markAllNotificationsAsRead(role).subscribe();
    this.cdr.markForCheck();
  }

  get currentPageTitle(): string {
    const url = this.router.url.split('?')[0];
    return ROUTE_TITLES[url] || 'THPT Nguyễn Du';
  }

  switchRole(role: 'Admin' | 'Librarian' | 'Reader'): void {
    this.authService.switchDemoRole(role);
    this.loadNotifications();
    const currentUrl = this.router.url.split('?')[0];
    if (role === 'Reader' && MANAGEMENT_ROUTES.includes(currentUrl)) {
      this.router.navigate(['/catalog']);
    } else if (role === 'Librarian' && currentUrl === '/monitoring') {
      this.router.navigate(['/dashboard']);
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
