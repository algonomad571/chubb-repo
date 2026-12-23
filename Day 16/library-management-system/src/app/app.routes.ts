import { Routes } from '@angular/router';
import { Dashboard } from './components/dashboard/dashboard';
import { Books } from './components/books/books';
import { Members } from './components/members/members';
import { Loans } from './components/loans/loans';

export const routes: Routes = [
  { path: '', component: Dashboard, title: 'Dashboard — Library Management System' },
  { path: 'books', component: Books, title: 'Books — Library Management System' },
  { path: 'members', component: Members, title: 'Members — Library Management System' },
  { path: 'loans', component: Loans, title: 'Loans — Library Management System' },
  { path: '**', redirectTo: '' },
];
