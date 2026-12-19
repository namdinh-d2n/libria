import { Component, OnInit, ChangeDetectorRef } from '@angular/core';
import { CommonModule } from '@angular/common';
import { FormsModule } from '@angular/forms';
import { ApiService } from '../../services/api.service';
import { Book, Category, Publisher, Author, BookCopy } from '../../models/library.models';

@Component({
  selector: 'app-books',
  standalone: true,
  imports: [CommonModule, FormsModule],
  templateUrl: './books.component.html',
  styleUrls: ['./books.component.scss']
})
export class BooksComponent implements OnInit {
  books: Book[] = [];
  categories: Category[] = [];
  publishers: Publisher[] = [];
  authors: Author[] = [];

  loading = true;
  searchQuery = '';
  selectedCategoryId: number = 0;
  onlyAvailable = false;

  // Modals state
  showBookModal = false;
  isEditing = false;
  currentBook: any = this.getEmptyBook();

  showCopiesModal = false;
  selectedBookForCopies: Book | null = null;
  newBarcode = '';
  newLocation = 'Kệ A1';

  alertMessage = '';
  alertType: 'success' | 'danger' = 'success';

  constructor(private apiService: ApiService, private cdr: ChangeDetectorRef) {}

  ngOnInit(): void {
    this.loadData();
    this.loadMetadata();
  }

  loadData(): void {
    this.loading = true;
    this.apiService.getBooks(
      this.searchQuery,
      this.selectedCategoryId > 0 ? this.selectedCategoryId : undefined,
      undefined,
      this.onlyAvailable ? true : undefined
    ).subscribe({
      next: (data) => {
        this.books = data;
        this.loading = false;
        this.cdr.markForCheck();
      },
      error: () => {
        this.loading = false;
        this.cdr.markForCheck();
      }
    });
  }

  loadMetadata(): void {
    this.apiService.getCategories().subscribe(c => { this.categories = c; this.cdr.markForCheck(); });
    this.apiService.getPublishers().subscribe(p => { this.publishers = p; this.cdr.markForCheck(); });
    this.apiService.getAuthors().subscribe(a => { this.authors = a; this.cdr.markForCheck(); });
  }

  openCreateModal(): void {
    this.isEditing = false;
    this.currentBook = this.getEmptyBook();
    this.showBookModal = true;
  }

  openEditModal(book: Book): void {
    this.isEditing = true;
    this.currentBook = { ...book };
    this.showBookModal = true;
  }

  closeBookModal(): void {
    this.showBookModal = false;
  }

  saveBook(): void {
    if (!this.currentBook.title || !this.currentBook.isbn) {
      this.showAlert('Vui lòng điền đầy đủ Tên sách và ISBN.', 'danger');
      return;
    }

    const payload = {
      ...this.currentBook,
      categoryName: this.currentBook.categoryName?.trim() || '',
      authorName: this.currentBook.authorName?.trim() || '',
      publisherName: this.currentBook.publisherName?.trim() || ''
    };

    if (this.isEditing) {
      this.apiService.updateBook(this.currentBook.bookId, payload).subscribe({
        next: () => {
          this.showAlert('Cập nhật đầu sách thành công!', 'success');
          this.closeBookModal();
          this.loadData();
          this.loadMetadata();
        },
        error: (err) => {
          this.showAlert(err.error?.message || 'Có lỗi xảy ra khi cập nhật.', 'danger');
        }
      });
    } else {
      this.apiService.createBook(payload).subscribe({
        next: () => {
          this.showAlert('Thêm đầu sách mới thành công!', 'success');
          this.closeBookModal();
          this.loadData();
          this.loadMetadata();
        },
        error: (err) => {
          this.showAlert(err.error?.message || 'Có lỗi xảy ra khi thêm sách.', 'danger');
        }
      });
    }
  }

  deleteBook(book: Book): void {
    if (confirm(`Bạn có chắc chắn muốn xóa đầu sách "${book.title}" không?`)) {
      this.apiService.deleteBook(book.bookId).subscribe({
        next: () => {
          this.showAlert('Xóa đầu sách thành công!', 'success');
          this.loadData();
        },
        error: (err) => {
          this.showAlert(err.error?.message || 'Không thể xóa sách đang có bản sao được mượn.', 'danger');
        }
      });
    }
  }

  // Manage Book Copies
  openCopiesModal(book: Book): void {
    this.selectedBookForCopies = book;
    this.newBarcode = `BC-${book.bookId.toString().padStart(4, '0')}-${(book.copies?.length || 0) + 1}`;
    this.newLocation = 'Kệ A1';
    this.showCopiesModal = true;
  }

  closeCopiesModal(): void {
    this.showCopiesModal = false;
    this.selectedBookForCopies = null;
    this.loadData();
  }

  addCopy(): void {
    if (!this.selectedBookForCopies || !this.newBarcode.trim()) return;

    this.apiService.addBookCopy(this.selectedBookForCopies.bookId, this.newBarcode.trim(), this.newLocation).subscribe({
      next: (copy) => {
        if (!this.selectedBookForCopies!.copies) this.selectedBookForCopies!.copies = [];
        this.selectedBookForCopies!.copies.push(copy);
        this.selectedBookForCopies!.totalCopies++;
        this.selectedBookForCopies!.availableCopies++;
        this.newBarcode = `BC-${this.selectedBookForCopies!.bookId.toString().padStart(4, '0')}-${this.selectedBookForCopies!.copies.length + 1}`;
        this.showAlert('Thêm bản sao barcode thành công!', 'success');
      },
      error: (err) => {
        this.showAlert(err.error?.message || 'Mã Barcode đã tồn tại.', 'danger');
      }
    });
  }

  deleteCopy(copy: BookCopy): void {
    if (confirm(`Xóa bản sao ${copy.barcode}?`)) {
      this.apiService.deleteBookCopy(copy.copyId).subscribe({
        next: () => {
          if (this.selectedBookForCopies) {
            this.selectedBookForCopies.copies = this.selectedBookForCopies.copies.filter(c => c.copyId !== copy.copyId);
            this.selectedBookForCopies.totalCopies--;
            if (copy.status === 'Sẵn sàng') this.selectedBookForCopies.availableCopies--;
          }
          this.showAlert('Xóa bản sao thành công!', 'success');
        },
        error: (err) => {
          this.showAlert(err.error?.message || 'Không thể xóa bản sao đang mượn.', 'danger');
        }
      });
    }
  }

  showAlert(msg: string, type: 'success' | 'danger'): void {
    this.alertMessage = msg;
    this.alertType = type;
    setTimeout(() => {
      this.alertMessage = '';
    }, 4000);
  }

  private getEmptyBook() {
    return {
      title: '',
      isbn: '',
      description: '',
      categoryName: '',
      authorName: '',
      publisherName: '',
      publishYear: new Date().getFullYear(),
      pageCount: 200,
      imageUrl: 'https://images.unsplash.com/photo-1544716278-ca5e3f4abd8c?w=500&auto=format&fit=crop&q=60'
    };
  }
}