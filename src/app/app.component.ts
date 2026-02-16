import { Component } from '@angular/core';

@Component({
  selector: 'app-root',
  templateUrl: './app.component.html',
  styleUrls: ['./app.component.css']
})
export class AppComponent {
  title = 'my-app';

  navigateToHome(): void {
    // Implement navigation logic here.  For example, using Angular Router:
    // this.router.navigate(['/home']);
    console.log('Navigating to Home (Home-v button clicked)');
    // Replace the console.log with actual navigation logic.
  }

  navigateToAbout(): void {
    // Implement navigation logic here.  For example, using Angular Router:
    // this.router.navigate(['/about']);
    console.log('Navigating to About');
    // Replace the console.log with actual navigation logic.
  }

  navigateToContact(): void {
    // Implement navigation logic here.  For example, using Angular Router:
    // this.router.navigate(['/contact']);
    console.log('Navigating to Contact');
    // Replace the console.log with actual navigation logic.
  }
}