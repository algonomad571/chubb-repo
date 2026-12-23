import { Injectable, computed, signal } from '@angular/core';
import { UserRole } from './models/ticket.model';

function readStoredRole(): UserRole {
  const saved = localStorage.getItem('role');
  return saved === 'admin' || saved === 'user' ? saved : '';
}

@Injectable({
  providedIn: 'root',
})
export class Auth {
  username = signal<string>(localStorage.getItem('username') ?? '');
  role = signal<UserRole>(readStoredRole());

  isLoggedIn = computed(() => this.username() !== '' && this.role() !== '');
  isAdmin = computed(() => this.isLoggedIn() && this.role() === 'admin');

  login(username: string, role: Exclude<UserRole, ''>) {
    localStorage.setItem('username', username);
    localStorage.setItem('role', role);

    this.username.set(username);
    this.role.set(role);
  }

  logout() {
    localStorage.removeItem('username');
    localStorage.removeItem('role');

    this.username.set('');
    this.role.set('');
  }
}
