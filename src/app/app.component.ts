import { Component, OnInit } from '@angular/core';
import { Router } from '@angular/router';

@Component({
  selector: 'app-root',
  templateUrl: './app.component.html',
  styleUrls: ['./app.component.css']
})
export class AppComponent implements OnInit {
  title = 'my-app';

  constructor(private router: Router) {}

  ngOnInit(): void {
    // Initialization logic here, if needed.
  }

  onHomeVButtonClick(): void {
    console.log('Home-v button clicked');
    // Example: Navigate to a specific route when the button is clicked.
    this.router.navigate(['/home-v']).then(() => {
      console.log("Navigation to /home-v completed.");
    }).catch(error => {
      console.error("Navigation to /home-v failed:", error);
    });
  }

  onHomeButtonClick(): void {
    console.log('Home button clicked');
    this.router.navigate(['/home']).then(() => {
      console.log("Navigation to /home completed.");
    }).catch(error => {
      console.error("Navigation to /home failed:", error);
    });
  }

  onAboutButtonClick(): void {
    console.log('About button clicked');
    this.router.navigate(['/about']).then(() => {
      console.log("Navigation to /about completed.");
    }).catch(error => {
      console.error("Navigation to /about failed:", error);
    });
  }

  onContactButtonClick(): void {
    console.log('Contact button clicked');
    this.router.navigate(['/contact']).then(() => {
      console.log("Navigation to /contact completed.");
    }).catch(error => {
      console.error("Navigation to /contact failed:", error);
    });
  }
}