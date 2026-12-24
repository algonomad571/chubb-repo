import { inject } from '@angular/core';
import { CanActivateFn, Router } from '@angular/router';
import { Auth } from './auth';

export const authGuard: CanActivateFn = () => {
  const auth = inject(Auth);
  const router = inject(Router);

  // TODO: If auth.isLoggedIn() is true, return true.
  // Otherwise, redirect to '/login' using router.createUrlTree(['/login']).
  return auth.isLoggedIn() ? true : router.createUrlTree(['/login']);
};
