import { Component } from '@angular/core';

@Component({
  selector: 'app-root',
  templateUrl: './app.component.html',
  styleUrls: ['./app.component.css']
})
export class AppComponent {
  title = 'Angular-o1';

  onHomeClick(): void {
    // Handle the click event for the Home-v button
    console.log('Home-v button clicked');
    // Add any specific logic you want to execute when the button is clicked
    this.navigateToHome();
  }

  navigateToHome(): void {
    // Implement navigation logic here.  For example, using the Router:
    // this.router.navigate(['/home']);

    // For a simple example, we can just reload the page:
    window.location.href = '/';
  }

  // Example of handling errors during navigation (if using Router)
  handleNavigationError(error: any): void {
    console.error('Navigation error:', error);
    // Optionally display an error message to the user
    alert('An error occurred while navigating to the home page.');
  }
}