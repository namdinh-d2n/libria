import { Component } from '@angular/core';
import { CommonModule } from '@angular/common';
import { FormsModule } from '@angular/forms';
import { Router } from '@angular/router';
import { AuthService } from '../../services/auth.service';

@Component({
  selector: 'app-login',
  standalone: true,
  imports: [CommonModule, FormsModule],
  templateUrl: './login.component.html',
  styleUrls: ['./login.component.scss']
})
export class LoginComponent {
  isRegister = false;

  usernameOrEmail = 'thuthu01';
  password = '123';

  // Register form
  regFullName = '';
  regUsername = '';
  regEmail = '';
  regPhone = '';
  regPassword = '';
  regReaderType = 'Học sinh';

  loading = false;
  errorMessage = '';
  successMessage = '';

  constructor(
    private authService: AuthService,
    private router: Router
  ) {}

  onLogin(): void {
    this.loading = true;
    this.errorMessage = '';

    this.authService.login({
      usernameOrEmail: this.usernameOrEmail,
      password: this.password
    }).subscribe({
      next: (user) => {
        this.loading = false;
        if (user.role === 'Reader') {
          this.router.navigate(['/catalog']);
        } else {
          this.router.navigate(['/dashboard']);
        }
      },
      error: (err) => {
        this.loading = false;
        this.errorMessage = err.error?.message || 'Đăng nhập không thành công. Kiểm tra lại thông tin.';
      }
    });
  }

  onRegister(): void {
    this.loading = true;
    this.errorMessage = '';

    this.authService.register({
      fullName: this.regFullName,
      username: this.regUsername,
      email: this.regEmail,
      phone: this.regPhone,
      password: this.regPassword,
      readerType: this.regReaderType
    }).subscribe({
      next: () => {
        this.loading = false;
        this.successMessage = 'Đăng ký thành công! Bạn có thể sử dụng ngay tài khoản độc giả.';
        this.router.navigate(['/catalog']);
      },
      error: (err) => {
        this.loading = false;
        this.errorMessage = err.error?.message || 'Đăng ký thất bại. Vui lòng thử lại.';
      }
    });
  }

  quickLogin(role: 'Admin' | 'Librarian' | 'Reader'): void {
    this.authService.switchDemoRole(role);
    if (role === 'Reader') {
      this.router.navigate(['/catalog']);
    } else {
      this.router.navigate(['/dashboard']);
    }
  }
}
