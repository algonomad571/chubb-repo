import { Injectable, inject, signal, computed } from '@angular/core';
import { HttpClient } from '@angular/common/http';
import { tap } from 'rxjs';

interface LoginResponse {
  accessToken: string;
  username: string;
  firstName: string;
}

@Injectable({
  providedIn: 'root',
})
export class Auth {
  http = inject(HttpClient);

  token = signal(localStorage.getItem('accessToken') ?? '');
  username = signal(localStorage.getItem('username') ?? '');
  role = signal(localStorage.getItem('role') ?? '');

  isLoggedIn = computed(() => this.token() !== '');
  isAdmin = computed(() => this.role() === 'admin');

  login(username: string, password: string) {
    return this.http
      .post<LoginResponse>('https://dummyjson.com/auth/login', {
        username,
        password,
      })
      .pipe(
        tap((response) => {
          const userRole = response.username === 'emilys' ? 'admin' : 'user';

          localStorage.setItem('accessToken', response.accessToken);
          localStorage.setItem('username', response.username);
          localStorage.setItem('role', userRole);

          this.token.set(response.accessToken);
          this.username.set(response.username);
          this.role.set(userRole);
        })
      );
  }

  logout() {
    localStorage.removeItem('accessToken');
    localStorage.removeItem('username');
    localStorage.removeItem('role');

    this.token.set('');
    this.username.set('');
    this.role.set('');
  }
}
