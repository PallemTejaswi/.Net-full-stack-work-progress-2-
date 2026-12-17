
import { Routes } from '@angular/router';

import { Login } from './login/login';
import { AdminDashboard } from './admin-dashboard/admin-dashboard';
import { EmployeeDashboard } from './employee-dashboard/employee-dashboard';
import { EmployeeList } from './employee-list/employee-list';
import { Unauthorized } from './unauthorized/unauthorized';

import { authGuard } from './guards/auth-guard';
import { roleGuard } from './guards/role-guard';

export const routes: Routes = [

  {
    path: 'login',
    component: Login
  },

  {
    path: 'admin/dashboard',
    component: AdminDashboard,
    canActivate: [authGuard, roleGuard],
    data: { role: 'ADMIN' }
  },

  {
    path: 'admin/employees',
    component: EmployeeList,
    canActivate: [authGuard, roleGuard],
    data: { role: 'ADMIN' }
  },

  {
    path: 'employee/dashboard',
    component: EmployeeDashboard,
    canActivate: [authGuard, roleGuard],
    data: { role: 'EMPLOYEE' }
  },

  {
    path: 'unauthorized',
    component: Unauthorized
  },

  {
    path: '',
    redirectTo: 'login',
    pathMatch: 'full'
  },

  {
    path: '**',
    redirectTo: 'login'
  }

];
