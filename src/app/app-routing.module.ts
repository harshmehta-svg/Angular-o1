import { NgModule } from '@angular/core';
import { RouterModule, Routes } from '@angular/router';
import { HomeComponent } from './home/home.component'; // Import the HomeComponent
import { AboutComponent } from './about/about.component'; // Example: Import AboutComponent
import { ContactComponent } from './contact/contact.component'; // Example: Import ContactComponent
import { NotFoundComponent } from './not-found/not-found.component'; // Import NotFoundComponent for 404

const routes: Routes = [
  { path: '', component: HomeComponent, pathMatch: 'full' }, // Route for the home page
  { path: 'home', component: HomeComponent }, // Explicit route for home
  { path: 'about', component: AboutComponent }, // Example route for about page
  { path: 'contact', component: ContactComponent }, // Example route for contact page
  { path: '**', component: NotFoundComponent }  // Wildcard route for a 404 page.  MUST BE LAST.
];

@NgModule({
  imports: [RouterModule.forRoot(routes)],
  exports: [RouterModule]
})
export class AppRoutingModule { }