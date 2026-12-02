import { Injectable, signal } from '@angular/core';
import { HttpClient } from '@angular/common/http';
import { Observable, tap } from 'rxjs';
import { User } from '../models/library.models';

@Injectable({
  providedIn: 'root'
})
export class AuthService {
  private apiUrl = 'http://localhost:5000/api/auth';
  private currentUserSignal = signal<User | null>(null);

  constructor(private http: HttpClient) {
    this.loadUserFromStorage();
  }

  get currentUser() {
    return this.currentUserSignal.asReadonly();
  }

  isLoggedIn(): boolean {
    return !!this.currentUserSignal();
  }

  isLibrarianOrAdmin(): boolean {
    const user = this.currentUserSignal();
    return user?.role === 'Admin' || user?.role === 'Librarian';
  }

  login(credentials: { usernameOrEmail: string; password: string }): Observable<User> {
    return this.http.post<User>(`${this.apiUrl}/login`, credentials).pipe(
      tap(user => {
        this.saveUser(user);
      })
    );
  }

  register(data: any): Observable<User> {
    return this.http.post<User>(`${this.apiUrl}/register`, data).pipe(
      tap(user => {
        this.saveUser(user);
      })
    );
  }

  logout() {
    localStorage.removeItem('libria_user');
    this.currentUserSignal.set(null);
  }

  private saveUser(user: User) {
    localStorage.setItem('libria_user', JSON.stringify(user));
    this.currentUserSignal.set(user);
  }

  private loadUserFromStorage() {
    try {
      const data = localStorage.getItem('libria_user');
      if (data) {
        this.currentUserSignal.set(JSON.parse(data));
      } else {
        // Mặc định đăng nhập demo Thủ thư nếu chưa đăng nhập để người dùng trải nghiệm ngay
        const defaultDemoUser: User = {
          userId: 2,
          username: 'thuthu01',
          fullName: 'Vũ Thị Mai (Thủ thư)',
          email: 'thuthu01@thuvien.edu.vn',
          role: 'Librarian',
          token: 'demo-token'
        };
        this.saveUser(defaultDemoUser);
      }
    } catch {
      this.currentUserSignal.set(null);
    }
  }

  // Tiện ích đổi vai trò nhanh trên header để demo
  switchDemoRole(role: 'Admin' | 'Librarian' | 'Reader') {
    if (role === 'Admin') {
      this.saveUser({
        userId: 1,
        username: 'admin',
        fullName: 'Quản trị viên Hệ thống',
        email: 'admin@thuvien.edu.vn',
        role: 'Admin'
      });
    } else if (role === 'Librarian') {
      this.saveUser({
        userId: 2,
        username: 'thuthu01',
        fullName: 'Vũ Thị Mai (Thủ thư)',
        email: 'thuthu01@thuvien.edu.vn',
        role: 'Librarian'
      });
    } else {
      this.saveUser({
        userId: 3,
        username: 'hocsinh01',
        fullName: 'Nguyễn Văn An (Độc giả - Học sinh)',
        email: 'an.nguyen@student.edu.vn',
        role: 'Reader',
        readerId: 1,
        cardNumber: 'DG2026001',
        readerType: 'Học sinh'
      });
    }
  }
}
