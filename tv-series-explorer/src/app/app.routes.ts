import { Routes } from '@angular/router';

import { Home } from './components/home/home';
import { Shows } from './components/shows/shows';
import { ShowDetails } from './components/show-details/show-details';
import { Episodes } from './components/episodes/episodes';

export const routes: Routes = [
  { path: '', redirectTo: 'home', pathMatch: 'full' },
  { path: 'home', component: Home },
  { path: 'shows', component: Shows },
  { path: 'shows/:id', component: ShowDetails },
  { path: 'shows/:id/episodes', component: Episodes },
  { path: '**', redirectTo: 'home' }
];
