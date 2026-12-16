import { Routes } from '@angular/router';
import { Filtler } from './filtler/filtler';
import { Home } from './home/home';


export const routes: Routes = [
  { path: 'home', component: Home },
  { path: 'cars', component: Filtler },
  
];
