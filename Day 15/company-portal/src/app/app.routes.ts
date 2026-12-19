import { Routes } from '@angular/router';
import { Home } from './home/home';
import { Login } from './login/login';
import { Payroll } from './payroll/payroll';
import { Reports } from './reports/reports';
import { authGuard } from './auth-guard';

export const routes: Routes = [
  { path: '', component: Home },
  { path: 'login', component: Login },
  { path: 'payroll', component: Payroll, canActivate: [authGuard] },
  { path: 'reports', component: Reports, canActivate: [authGuard] },
  { path: '**', redirectTo: '' },
];
