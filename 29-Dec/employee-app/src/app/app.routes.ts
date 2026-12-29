import { Routes } from '@angular/router';
import { Home } from './pages/home/home';
import { Employees } from './pages/employees/employees';
import { Contact } from './pages/contact/contact';

export const routes: Routes = [
  { path: '', component: Home, title: 'Home - Employee Portal' },
  { path: 'employees', component: Employees, title: 'Employees - Employee Portal' },
  { path: 'contact', component: Contact, title: 'Contact Us - Employee Portal' },
  { path: '**', redirectTo: '' },
];
