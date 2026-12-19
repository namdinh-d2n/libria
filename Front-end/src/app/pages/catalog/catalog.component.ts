import { Component, OnInit, ChangeDetectorRef } from '@angular/core';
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
    this.apiService.getCategories().subscribe(c => { this.categories = c; this.cdr.markForCheck(); });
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
        this.cdr.markForCheck();
      },
      error: () => {
        this.loading = false;
        this.cdr.markForCheck();
      }
    });
  }

  viewDetail(book: Book): void {
    this.selectedBook = book;
  }

  closeDetail(): void {
    this.selectedBook = null;
  }
}
