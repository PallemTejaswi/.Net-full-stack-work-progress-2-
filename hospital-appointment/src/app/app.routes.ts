
import { Routes } from '@angular/router';

import { Home } from './components/home/home';
import { Appointments } from './components/appointments/appointments';

export const routes: Routes = [
  {
    path: '',
    redirectTo: 'home',
    pathMatch: 'full'
  },
  {
    path: 'home',
    component: Home
  },
  {
    path: 'appointments',
    component: Appointments
  },
  {
    path: '**',
    redirectTo: 'home'
  }
];
