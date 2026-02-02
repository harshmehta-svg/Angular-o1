import { NgModule } from '@angular/core';
import { Routes, RouterModule } from '@angular/router';
import { HomeComponent } from './features/home/home.component';

/**
 * Application routing configuration.
 * 
 * This module sets up the main application routes, including a default redirect to the home page.
 */
const routes: Routes = [
  // Default redirect to home page
  { path: '', redirectTo: '/home', pathMatch: 'full' },
  // Home page route
  { path: 'home', component: HomeComponent }
];

@NgModule({
  // Import RouterModule and configure it with the application routes
  imports: [RouterModule.forRoot(routes)],
  // Export RouterModule to make it available to other modules
  exports: [RouterModule]
})
export class AppRoutingModule { }