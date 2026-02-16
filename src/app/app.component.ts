import { Component, OnInit } from '@angular/core';
import { Router } from '@angular/router';

@Component({
  selector: 'app-root',
  templateUrl: './app.component.html',
  styleUrls: ['./app.component.css']
})
export class AppComponent implements OnInit {
  title = 'Angular-o1';

  constructor(private router: Router) {}

  ngOnInit(): void {
    // Initialization logic here, if needed. For example, fetching initial data.
  }

  onHomeClick(): void {
    console.log('Home-v button clicked');
    this.router.navigate(['/home']).then(() => {
      console.log('Navigation to home successful');
    }).catch(error => {
      console.error('Navigation to home failed:', error);
      // Handle navigation error appropriately, e.g., display an error message to the user.
    });
  }

  // Example of another function that might be needed
  goToAbout(): void {
    this.router.navigate(['/about']).then(() => {
      console.log('Navigation to about successful');
    }).catch(error => {
      console.error('Navigation to about failed:', error);
    });
  }

  // Example of error handling function
  private handleError(error: any): void {
    console.error('An error occurred:', error);
    // Display a user-friendly error message or log the error to a server.
  }
}