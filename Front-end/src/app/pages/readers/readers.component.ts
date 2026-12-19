import { Component, OnInit, ChangeDetectorRef } from '@angular/core';
import { CommonModule } from '@angular/common';
import { FormsModule } from '@angular/forms';
import { ApiService } from '../../services/api.service';
import { Reader } from '../../models/library.models';

@Component({
  selector: 'app-readers',
  standalone: true,
  imports: [CommonModule, FormsModule],
  templateUrl: './readers.component.html',
  styleUrls: ['./readers.component.scss']
})
export class ReadersComponent implements OnInit {
  readers: Reader[] = [];
  loading = true;
  searchQuery = '';
  selectedType = '';
  selectedStatus = '';

  showReaderModal = false;
  isEditing = false;
  currentReader: any = this.getEmptyReader();

  showPayModal = false;
  selectedReaderForPay: Reader | null = null;
  payAmount = 0;

  alertMessage = '';
  alertType: 'success' | 'danger' = 'success';

  constructor(private apiService: ApiService, private cdr: ChangeDetectorRef) {}

  ngOnInit(): void {
    this.loadData();
  }

  loadData(): void {
    this.loading = true;
    this.apiService.getReaders(this.searchQuery, this.selectedType, this.selectedStatus).subscribe({
      next: (data) => {
        this.readers = data;
        this.loading = false;
        this.cdr.markForCheck();
      },
      error: () => {
        this.loading = false;
        this.cdr.markForCheck();
      }
    });
  }

  openCreateModal(): void {
    this.isEditing = false;
    this.currentReader = this.getEmptyReader();
    this.showReaderModal = true;
  }

  openEditModal(reader: Reader): void {
    this.isEditing = true;
    this.currentReader = { ...reader };
    this.showReaderModal = true;
  }

  closeReaderModal(): void {
    this.showReaderModal = false;
  }

  saveReader(): void {
    if (!this.currentReader.fullName || !this.currentReader.email) {
      this.showAlert('Vui lòng điền đầy đủ Họ tên và Email.', 'danger');
      return;
    }

    if (this.isEditing) {
      this.apiService.updateReader(this.currentReader.readerId, this.currentReader).subscribe({
        next: () => {
          this.showAlert('Cập nhật độc giả thành công!', 'success');
          this.closeReaderModal();
          this.loadData();
        },
        error: (err) => {
          this.showAlert(err.error?.message || 'Có lỗi xảy ra khi cập nhật.', 'danger');
        }
      });
    } else {
      this.apiService.createReader(this.currentReader).subscribe({
        next: () => {
          this.showAlert('Thêm thẻ độc giả mới thành công!', 'success');
          this.closeReaderModal();
          this.loadData();
        },
        error: (err) => {
          this.showAlert(err.error?.message || 'Có lỗi xảy ra khi thêm độc giả.', 'danger');
        }
      });
    }
  }

  toggleCardStatus(reader: Reader): void {
    const action = reader.cardStatus === 'Hoạt động' ? 'KHÓA' : 'MỞ KHÓA';
    if (confirm(`Bạn có chắc muốn ${action} thẻ của độc giả ${reader.fullName}?`)) {
      this.apiService.toggleReaderStatus(reader.readerId).subscribe({
        next: () => {
          this.showAlert(`Đã ${action} thẻ thành công!`, 'success');
          this.loadData();
        },
        error: () => {
          this.showAlert('Thao tác không thành công.', 'danger');
        }
      });
    }
  }

  extendCard(reader: Reader): void {
    if (confirm(`Gia hạn thẻ độc giả ${reader.fullName} thêm 12 tháng?`)) {
      this.apiService.extendReaderCard(reader.readerId, 12).subscribe({
        next: () => {
          this.showAlert('Gia hạn thẻ thành công thêm 1 năm!', 'success');
          this.loadData();
        },
        error: () => {
          this.showAlert('Có lỗi khi gia hạn thẻ.', 'danger');
        }
      });
    }
  }

  openPayModal(reader: Reader): void {
    this.selectedReaderForPay = reader;
    this.payAmount = reader.debtAmount;
    this.showPayModal = true;
  }

  closePayModal(): void {
    this.showPayModal = false;
    this.selectedReaderForPay = null;
  }

  confirmPayDebt(): void {
    if (!this.selectedReaderForPay || this.payAmount <= 0) return;

    this.apiService.payReaderDebt(this.selectedReaderForPay.readerId, this.payAmount).subscribe({
      next: () => {
        this.showAlert(`Đã thu ${this.payAmount.toLocaleString()} đ tiền phạt của độc giả!`, 'success');
        this.closePayModal();
        this.loadData();
      },
      error: () => {
        this.showAlert('Thu tiền phạt thất bại.', 'danger');
      }
    });
  }

  showAlert(msg: string, type: 'success' | 'danger'): void {
    this.alertMessage = msg;
    this.alertType = type;
    setTimeout(() => {
      this.alertMessage = '';
    }, 4000);
  }

  private getEmptyReader() {
    return {
      fullName: '',
      email: '',
      phone: '',
      readerType: 'Học sinh',
      cardStatus: 'Hoạt động'
    };
  }
}
