import { Component, OnInit } from '@angular/core';

@Component({
  selector: 'app-root',
  templateUrl: './app.component.html',
  styleUrls: ['./app.component.css']
})
export class AppComponent implements OnInit {
  title = 'my-app';
  message: string = '';

  ngOnInit(): void {
    this.message = 'Welcome to My App!';
  }

  onHomeClick(): void {
    this.message = 'Home button clicked!';
    // Perform any other actions needed when the Home button is clicked
    console.log('Home button clicked');
  }

  onHomeVClick(): void {
    this.message = 'Home-v button clicked!';
    // Perform any other actions needed when the Home-v button is clicked
    console.log('Home-v button clicked');
  }

  // Example of another function that might be needed
  updateMessage(newMessage: string): void {
    this.message = newMessage;
  }
}