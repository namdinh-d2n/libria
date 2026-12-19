import { Routes } from '@angular/router';
import { DashboardComponent } from './pages/dashboard/dashboard.component';
import { BooksComponent } from './pages/books/books.component';
import { ReadersComponent } from './pages/readers/readers.component';
import { BorrowReturnComponent } from './pages/borrow-return/borrow-return.component';
import { CatalogComponent } from './pages/catalog/catalog.component';
import { MyLoansComponent } from './pages/my-loans/my-loans.component';
import { LoginComponent } from './pages/login/login.component';
import { MonitoringComponent } from './pages/monitoring/monitoring.component';

export const routes: Routes = [
  { path: '', redirectTo: 'dashboard', pathMatch: 'full' },
  { path: 'dashboard', component: DashboardComponent },
  { path: 'books', component: BooksComponent },
  { path: 'readers', component: ReadersComponent },
  { path: 'borrow-return', component: BorrowReturnComponent },
  { path: 'catalog', component: CatalogComponent },
  { path: 'my-loans', component: MyLoansComponent },
  { path: 'monitoring', component: MonitoringComponent },
  { path: 'login', component: LoginComponent },
  { path: '**', redirectTo: 'dashboard' }
];
