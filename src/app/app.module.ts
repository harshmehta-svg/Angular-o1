import { BrowserModule } from '@angular/platform-browser';
import { NgModule } from '@angular/core';
import { FormsModule } from '@angular/forms'; // Import FormsModule for potential form usage in the sidebar or app
import { HttpClientModule } from '@angular/common/http'; // Import HttpClientModule for potential API calls
import { RouterModule, Routes } from '@angular/router'; // Import RouterModule for routing functionality

import { AppComponent } from './app.component';
import { SidebarComponent } from './sidebar/sidebar.component';
import { HomeComponent } from './home/home.component'; // Example component - replace with your actual components
import { AboutComponent } from './about/about.component'; // Example component - replace with your actual components
import { ContactComponent } from './contact/contact.component'; // Example component - replace with your actual components
import { PageNotFoundComponent } from './page-not-found/page-not-found.component'; // Component for handling 404 errors

// Define application routes
const appRoutes: Routes = [
  { path: 'home', component: HomeComponent },
  { path: 'about', component: AboutComponent },
  { path: 'contact', component: ContactComponent },
  { path: '', redirectTo: '/home', pathMatch: 'full' }, // Redirect empty path to home
  { path: '**', component: PageNotFoundComponent } // Wildcard route for 404 page
];

@NgModule({
  declarations: [
    AppComponent,
    SidebarComponent,
    HomeComponent,
    AboutComponent,
    ContactComponent,
    PageNotFoundComponent
  ],
  imports: [
    BrowserModule,
    FormsModule, // Add FormsModule to imports
    HttpClientModule, // Add HttpClientModule to imports
    RouterModule.forRoot(appRoutes, { useHash: false }) // Configure RouterModule with routes
  ],
  providers: [],
  bootstrap: [AppComponent]
})
export class AppModule { }