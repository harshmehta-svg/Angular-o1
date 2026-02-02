import { Component } from '@angular/core';

@Component({
  selector: 'app-header',
  templateUrl: './header.component.html',
  styleUrls: ['./header.component.css']
})
export class HeaderComponent {
  constructor() { }

  homeButtonClicked(): void {
    // Add logic to handle the 'Home' button click event
    console.log('Home button clicked');
  }

  get homeButtonText(): string {
    return 'Home';
  }
}