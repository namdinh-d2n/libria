import { Component, OnInit, ChangeDetectorRef, DestroyRef, inject } from '@angular/core';
import { CommonModule } from '@angular/common';
import { takeUntilDestroyed } from '@angular/core/rxjs-interop';
import { interval } from 'rxjs';
import { ApiService } from '../../services/api.service';

@Component({
  selector: 'app-monitoring',
  standalone: true,
  imports: [CommonModule],
  template: `
    <div class="container-fluid py-4">
      <div class="d-flex justify-content-between align-items-center mb-4">
        <div>
          <h3 class="fw-bold text-dark mb-1">
            <i class="bi bi-activity text-primary me-2"></i>Giám Sát Hệ Thống (Admin)
          </h3>
          <p class="text-muted mb-0">Theo dõi sức khỏe API, kết nối cơ sở dữ liệu và tài nguyên hệ thống theo thời gian thực</p>
        </div>
        <button class="btn btn-primary btn-sm" (click)="loadHealth()" [disabled]="loading">
          <i class="bi bi-arrow-clockwise me-1"></i> Làm mới
        </button>
      </div>

      <div *ngIf="health" class="row g-4">
        <div class="col-md-3">
          <div class="card border-0 shadow-sm p-3 h-100">
            <div class="text-muted small mb-1">Trạng thái API</div>
            <div class="d-flex align-items-center gap-2">
              <span class="badge rounded-pill" [ngClass]="health.status === 'healthy' ? 'bg-success' : 'bg-danger'">
                {{ health.status === 'healthy' ? 'Hoạt động tốt' : 'Mất kết nối / Lỗi' }}
              </span>
            </div>
            <div class="text-secondary small mt-2">Môi trường: <strong>{{ health.environment }}</strong></div>
          </div>
        </div>

        <div class="col-md-3">
          <div class="card border-0 shadow-sm p-3 h-100">
            <div class="text-muted small mb-1">Cơ sở dữ liệu</div>
            <div class="fw-bold fs-5 text-dark">{{ health.database?.provider }}</div>
            <div class="small mt-2" [ngClass]="health.database?.connected ? 'text-success' : 'text-danger'">
              <i class="bi" [ngClass]="health.database?.connected ? 'bi-check-circle-fill' : 'bi-x-circle-fill'"></i>
              {{ health.database?.connected ? 'Đã kết nối' : 'Chưa kết nối' }}
            </div>
          </div>
        </div>

        <div class="col-md-3">
          <div class="card border-0 shadow-sm p-3 h-100">
            <div class="text-muted small mb-1">Thời gian hoạt động (Uptime)</div>
            <div class="fw-bold fs-5 text-dark">{{ health.uptimeSeconds }} giây</div>
            <div class="text-secondary small mt-2">Tự động cập nhật mỗi 10 giây</div>
          </div>
        </div>

        <div class="col-md-3">
          <div class="card border-0 shadow-sm p-3 h-100">
            <div class="text-muted small mb-1">Bộ nhớ RAM đang dùng</div>
            <div class="fw-bold fs-5 text-dark">{{ health.memoryUsageMb }} MB</div>
            <div class="text-secondary small mt-2">Cập nhật: {{ health.timestamp | date:'HH:mm:ss dd/MM' }}</div>
          </div>
        </div>
      </div>
    </div>
  `
})
export class MonitoringComponent implements OnInit {
  health: any = null;
  loading = false;
  private destroyRef = inject(DestroyRef);

  constructor(private apiService: ApiService, private cdr: ChangeDetectorRef) {}

  ngOnInit(): void {
    this.loadHealth();
    interval(10000)
      .pipe(takeUntilDestroyed(this.destroyRef))
      .subscribe(() => this.loadHealth());
  }

  loadHealth(): void {
    this.loading = true;
    this.apiService.getSystemHealth().subscribe((data) => {
      this.health = data;
      this.loading = false;
      this.cdr.markForCheck();
    });
  }
}
