import { Component, OnInit, ChangeDetectorRef } from '@angular/core';
import { CommonModule } from '@angular/common';
import { FormsModule } from '@angular/forms';
import { ApiService } from '../../services/api.service';
import { Reader, Book, BorrowSlip } from '../../models/library.models';

@Component({
  selector: 'app-borrow-return',
  standalone: true,
  imports: [CommonModule, FormsModule],
  templateUrl: './borrow-return.component.html',
  styleUrls: ['./borrow-return.component.scss']
})
export class BorrowReturnComponent implements OnInit {
  activeTab: 'borrow' | 'return' = 'borrow';

  // Left Column - Reader State
  cardNumberInput = 'DG2026001';
  currentReader: Reader | null = null;
  readerValidation: { valid: boolean; message: string; remainingLimit?: number } | null = null;
  checkingReader = false;

  // Tab 1: Borrow State
  barcodeInput = '';
  selectedBarcodes: string[] = [];
  borrowNotes = '';
  creatingSlip = false;

  // Tab 2: Return State
  returnBarcodeInput = 'BC-VT001';
  returnCondition = 'Bình thường';
  compensationAmount = 0;
  payImmediately = true;
  lastReturnResult: any = null;
  returningBook = false;

  // Active Slips Table
  activeSlips: BorrowSlip[] = [];
  readers: Reader[] = [];
  slipsFilter = 'Đang mượn';
  slipsSearch = '';

  alertMessage = '';
  alertType: 'success' | 'danger' = 'success';

  constructor(private apiService: ApiService, private cdr: ChangeDetectorRef) {}

  ngOnInit(): void {
    this.checkReader();
    this.loadSlips();
    this.apiService.getReaders().subscribe((data) => {
      this.readers = data;
      this.cdr.markForCheck();
    });
  }

  // --- READER LOOKUP & VALIDATION ---
  checkReader(): void {
    if (!this.cardNumberInput.trim()) return;

    this.checkingReader = true;
    this.apiService.getReaderByCard(this.cardNumberInput.trim()).subscribe({
      next: (reader) => {
        this.currentReader = reader;
        this.validateCurrentReader();
        this.checkingReader = false;
        this.cdr.markForCheck();
      },
      error: () => {
        this.currentReader = null;
        this.readerValidation = {
          valid: false,
          message: `Không tìm thấy thẻ độc giả "${this.cardNumberInput}".`
        };
        this.checkingReader = false;
        this.cdr.markForCheck();
      }
    });
  }

  validateCurrentReader(): void {
    if (!this.currentReader) return;

    this.apiService.validateBorrow(this.currentReader.cardNumber, this.selectedBarcodes).subscribe({
      next: (res: any) => {
        this.readerValidation = res;
        this.cdr.markForCheck();
      },
      error: (err) => {
        this.readerValidation = {
          valid: false,
          message: err.error?.message || 'Lỗi kiểm tra điều kiện mượn.'
        };
      }
    });
  }

  // --- TAB 1: BORROW WORKFLOW ---
  addBarcodeToBorrow(): void {
    const code = this.barcodeInput.trim().toUpperCase();
    if (!code) return;

    if (this.selectedBarcodes.includes(code)) {
      this.showAlert('Mã barcode này đã có trong danh sách mượn.', 'danger');
      return;
    }

    this.selectedBarcodes.push(code);
    this.barcodeInput = '';
    this.validateCurrentReader();
  }

  removeBarcode(code: string): void {
    this.selectedBarcodes = this.selectedBarcodes.filter(b => b !== code);
    this.validateCurrentReader();
  }

  confirmBorrow(): void {
    if (!this.currentReader || this.selectedBarcodes.length === 0) {
      this.showAlert('Vui lòng chọn thẻ độc giả và ít nhất 1 cuốn sách để mượn.', 'danger');
      return;
    }

    if (this.readerValidation && !this.readerValidation.valid) {
      this.showAlert(this.readerValidation.message, 'danger');
      return;
    }

    this.creatingSlip = true;
    this.apiService.createBorrowSlip(this.currentReader.cardNumber, this.selectedBarcodes, this.borrowNotes).subscribe({
      next: (slip) => {
        this.showAlert(`Lập phiếu mượn ${slip.slipCode} thành công! Hạn trả: ${new Date(slip.dueDate).toLocaleDateString()}`, 'success');
        this.selectedBarcodes = [];
        this.borrowNotes = '';
        this.creatingSlip = false;
        this.checkReader();
        this.loadSlips();
      },
      error: (err) => {
        this.showAlert(err.error?.message || 'Có lỗi xảy ra khi tạo phiếu mượn.', 'danger');
        this.creatingSlip = false;
      }
    });
  }

  // --- TAB 2: RETURN WORKFLOW ---
  confirmReturn(): void {
    const barcode = this.returnBarcodeInput.trim().toUpperCase();
    if (!barcode) {
      this.showAlert('Vui lòng nhập hoặc quét mã barcode cuốn sách cần trả.', 'danger');
      return;
    }

    this.returningBook = true;
    this.apiService.returnBook(barcode, this.returnCondition, this.compensationAmount, this.payImmediately).subscribe({
      next: (res) => {
        this.lastReturnResult = res;
        this.showAlert(`Đã xử lý trả sách [${res.barcode}] thành công!`, 'success');
        this.returningBook = false;
        this.loadSlips();
        if (this.currentReader) {
          this.checkReader();
        }
      },
      error: (err) => {
        this.showAlert(err.error?.message || 'Không thể trả sách. Vui lòng kiểm tra lại mã vạch.', 'danger');
        this.returningBook = false;
      }
    });
  }

  loadSlips(): void {
    this.apiService.getBorrowSlips(this.slipsFilter || undefined, this.slipsSearch || undefined).subscribe({
      next: (data) => {
        this.activeSlips = data;
      }
    });
  }

  quickScan(barcode: string): void {
    if (this.activeTab === 'borrow') {
      this.barcodeInput = barcode;
      this.addBarcodeToBorrow();
    } else {
      this.returnBarcodeInput = barcode;
    }
  }

  showAlert(msg: string, type: 'success' | 'danger'): void {
    this.alertMessage = msg;
    this.alertType = type;
    setTimeout(() => {
      this.alertMessage = '';
    }, 4500);
  }
}
