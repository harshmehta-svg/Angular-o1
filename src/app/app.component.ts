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
    // Initialization logic here, if needed.  For example, fetching initial data.
  }

  onHomeClick(): void {
    console.log('Home-v button clicked');
    this.router.navigate(['/home']).then(() => {
      console.log('Navigation to home successful');
    }).catch(error => {
      console.error('Navigation to home failed:', error);
      // Handle the error appropriately, e.g., display an error message to the user.
    });
  }

  // Example of another navigation method
  navigateTo(route: string): void {
    this.router.navigate([route]).then(() => {
      console.log(`Navigation to ${route} successful`);
    }).catch(error => {
      console.error(`Navigation to ${route} failed:`, error);
      // Handle the error appropriately
    });
  }

  // Example of handling more complex navigation with parameters
  navigateToWithParams(route: string, params: any): void {
    this.router.navigate([route, params]).then(() => {
      console.log(`Navigation to ${route} with params successful`);
    }).catch(error => {
      console.error(`Navigation to ${route} with params failed:`, error);
      // Handle the error appropriately
    });
  }

  // Example of using query parameters in navigation
  navigateToWithQueryParams(route: string, queryParams: any): void {
    this.router.navigate([route], { queryParams: queryParams }).then(() => {
      console.log(`Navigation to ${route} with query params successful`);
    }).catch(error => {
      console.error(`Navigation to ${route} with query params failed:`, error);
      // Handle the error appropriately
    });
  }

  // Example of handling fragment navigation (navigating to a specific section of a page)
  navigateToWithFragment(route: string, fragment: string): void {
    this.router.navigate([route], { fragment: fragment }).then(() => {
      console.log(`Navigation to ${route} with fragment successful`);
    }).catch(error => {
      console.error(`Navigation to ${route} with fragment failed:`, error);
      // Handle the error appropriately
    });
  }

  // Example error handling function
  handleNavigationError(error: any, route: string): void {
    console.error(`Navigation to ${route} failed:`, error);
    // Display a user-friendly error message
    alert(`Navigation to ${route} failed. Please try again later.`);
  }
}