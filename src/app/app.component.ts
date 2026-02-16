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
    // Initialization logic can be placed here
  }

  onHomeClick(): void {
    console.log('Home-v button clicked');
    this.router.navigate(['/home']).then(() => {
      console.log('Navigation to home successful');
    }).catch(error => {
      console.error('Navigation to home failed:', error);
      // Handle navigation error appropriately, e.g., display an error message to the user
    });
  }

  goToPage(pageName: string): void {
    this.router.navigate([`${pageName}`]).then(() => {
      console.log(`Navigation to ${pageName} successful`);
    }).catch(error => {
      console.error(`Navigation to ${pageName} failed:`, error);
      // Handle navigation error appropriately
    });
  }

  // Example of handling more complex navigation with parameters
  navigateToDetails(id: number): void {
    this.router.navigate(['/details', id]).then(() => {
      console.log(`Navigation to details with id ${id} successful`);
    }).catch(error => {
      console.error(`Navigation to details with id ${id} failed:`, error);
      // Handle navigation error appropriately
    });
  }

  // Example of using query parameters
  search(query: string): void {
    this.router.navigate(['/search'], { queryParams: { q: query } }).then(() => {
      console.log(`Navigation to search with query ${query} successful`);
    }).catch(error => {
      console.error(`Navigation to search with query ${query} failed:`, error);
      // Handle navigation error appropriately
    });
  }

  // Error handling example
  private handleError(error: any): void {
    console.error('An error occurred:', error);
    // Implement more sophisticated error handling, such as displaying a user-friendly message
    // or logging the error to a server.
  }
}