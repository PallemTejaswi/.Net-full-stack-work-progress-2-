
import { inject } from '@angular/core';
import { CanActivateFn, Router } from '@angular/router';
import { Auth } from '../services/auth';

export const roleGuard: CanActivateFn = (route, state) => {

  const auth = inject(Auth);
  const router = inject(Router);

  const requiredRole = route.data['role'];
  const userRole = auth.getRole();

  if (userRole === requiredRole) {
    return true;
  }

  return router.createUrlTree(['/unauthorized']);
};
