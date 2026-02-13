import { Component } from '@angular/core';

@Component({
  selector: 'app-root',
  templateUrl: './app.component.html',
  styleUrls: ['./app.component.css']
})
export class AppComponent {
  title = 'Angular-o1';

  onVHomeClick(): void {
    console.log('V-Home button clicked');
    // Add logic to navigate to home or perform desired action
  }
}