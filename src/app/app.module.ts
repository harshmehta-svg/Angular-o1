import { BrowserModule } from '@angular/platform-browser';
import { NgModule } from '@angular/core';
import { FormsModule } from '@angular/forms'; // Import FormsModule for two-way data binding
import { BrowserAnimationsModule } from '@angular/platform-browser/animations'; // Import BrowserAnimationsModule for animations

import { AppComponent } from './app.component';
import { SidebarComponent } from './sidebar/sidebar.component';
import { ContentComponent } from './content/content.component'; // Import ContentComponent
import { HeaderComponent } from './header/header.component'; // Import HeaderComponent

import { MatSidenavModule } from '@angular/material/sidenav'; // Import MatSidenavModule
import { MatToolbarModule } from '@angular/material/toolbar'; // Import MatToolbarModule
import { MatIconModule } from '@angular/material/icon'; // Import MatIconModule
import { MatButtonModule } from '@angular/material/button'; // Import MatButtonModule
import { MatListModule } from '@angular/material/list'; // Import MatListModule
import { MatExpansionModule } from '@angular/material/expansion'; // Import MatExpansionModule
import { RouterModule, Routes } from '@angular/router'; // Import RouterModule and Routes

const appRoutes: Routes = [
  { path: 'content', component: ContentComponent },
  { path: '',   redirectTo: '/content', pathMatch: 'full' },
  // { path: '**', component: PageNotFoundComponent } // Optional: Add a 404 page
];

@NgModule({
  declarations: [
    AppComponent,
    SidebarComponent,
    ContentComponent,
    HeaderComponent
  ],
  imports: [
    BrowserModule,
    FormsModule,
    BrowserAnimationsModule,
    MatSidenavModule,
    MatToolbarModule,
    MatIconModule,
    MatButtonModule,
    MatListModule,
    MatExpansionModule,
    RouterModule.forRoot(
      appRoutes,
      { enableTracing: false } // <-- debugging purposes only
    )
  ],
  providers: [],
  bootstrap: [AppComponent]
})
export class AppModule { }