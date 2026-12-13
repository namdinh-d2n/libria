import { Component, OnInit } from '@angular/core';
import { ChangeDetectorRef } from '@angular/core';
import { CommonModule } from '@angular/common';
import { FormsModule } from '@angular/forms';
import { ApiService } from '../../services/api.service';
import { Book, Category } from '../../models/library.models';

@Component({
  selector: 'app-catalog',
  standalone: true,
  imports: [CommonModule, FormsModule],
  templateUrl: './catalog.component.html',
  styleUrls: ['./catalog.component.scss']
})
export class CatalogComponent implements OnInit {
  books: Book[] = [];
  categories: Category[] = [];
  searchQuery = '';
  selectedCategoryId = 0;
  selectedBook: Book | null = null;
  loading = true;

  constructor(private apiService: ApiService, private cdr: ChangeDetectorRef) {}

  ngOnInit(): void {
    this.loadData();
    this.apiService.getCategories().subscribe(c => this.categories = c);
  }

  loadData(): void {
    this.loading = true;
    this.apiService.getBooks(
      this.searchQuery,
      this.selectedCategoryId > 0 ? this.selectedCategoryId : undefined
    ).subscribe({
      next: (data) => {
        this.books = data;
        this.loading = false;
        this.cdr.detectChanges();
      },
      error: (err) => {
        console.error('Không thể tải danh mục sách:', err);
        this.books = [];
        this.loading = false;
        this.cdr.detectChanges();
      }
    });
  }

  handleImageError(event: Event): void {
    const image = event.target as HTMLImageElement;
    image.onerror = null;
    image.src = 'data:image/svg+xml;charset=UTF-8,' + encodeURIComponent(
      '<svg xmlns="http://www.w3.org/2000/svg" width="480" height="320"><rect width="100%" height="100%" fill="#edf4f2"/><text x="50%" y="50%" dominant-baseline="middle" text-anchor="middle" fill="#64748b" font-family="Arial" font-size="22">Không có ảnh bìa</text></svg>'
    );
  }

  viewDetail(book: Book): void {
    this.selectedBook = book;
  }

  closeDetail(): void {
    this.selectedBook = null;
  }
}
