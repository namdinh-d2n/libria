import { Component, OnInit } from '@angular/core';
import { CommonModule } from '@angular/common';
import { ApiService } from '../../services/api.service';
import { AuthService } from '../../services/auth.service';
import { BorrowSlip, Reader } from '../../models/library.models';

@Component({
  selector: 'app-my-loans',
  standalone: true,
  imports: [CommonModule],
  templateUrl: './my-loans.component.html',
  styleUrls: ['./my-loans.component.scss']
})
export class MyLoansComponent implements OnInit {
  slips: BorrowSlip[] = [];
  readerInfo: Reader | null = null;
  loading = true;

  constructor(
    private apiService: ApiService,
    public authService: AuthService
  ) {}

  ngOnInit(): void {
    this.loadMyLoans();
  }

  loadMyLoans(): void {
    const user = this.authService.currentUser();
    const readerId = user?.readerId || 1;

    this.loading = true;
    this.apiService.getReaderHistory(readerId).subscribe({
      next: (data) => {
        this.slips = data;
        this.loading = false;
      },
      error: () => {
        this.loading = false;
      }
    });

    if (user?.cardNumber) {
      this.apiService.getReaderByCard(user.cardNumber).subscribe({
        next: (r) => this.readerInfo = r
      });
    }
  }
}
