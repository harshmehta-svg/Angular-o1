import { Component } from '@angular/core';
import { Router } from '@angular/router';

@Component({
  selector: 'app-root',
  templateUrl: './app.component.html',
  styleUrls: ['./app.component.css']
})
export class AppComponent {
  title = 'Angular-o1';

  constructor(private router: Router) { }

  onVHomeClick(): void {
    // Navigate to the home route when 'V-Home' button is clicked
    this.router.navigate(['/']);
  }
}