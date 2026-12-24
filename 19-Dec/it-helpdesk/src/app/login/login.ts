import { Component, inject } from '@angular/core';
import { Router } from '@angular/router';
import { Auth } from '../auth';

@Component({
  selector: 'app-login',
  imports: [],
  templateUrl: './login.html',
  styleUrl: './login.css',
})
export class Login {
  private auth = inject(Auth);
  private router = inject(Router);

  // TODO: Call this.auth.login('demo-admin', 'admin') and navigate to '/dashboard/tickets'.
  loginAsAdmin() {
    this.auth.login('demo-admin', 'admin');
    this.router.navigate(['/dashboard/tickets']);
  }

  // TODO: Call this.auth.login('demo-user', 'user') and navigate to '/dashboard/tickets'.
  loginAsUser() {
    this.auth.login('demo-user', 'user');
    this.router.navigate(['/dashboard/tickets']);
  }
}
