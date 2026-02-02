import { Component, OnInit } from '@angular/core';

/**
 * Header component with a 'hello user' button.
 */
@Component({
  selector: 'app-header',
  template: `
    <header>
      <button (click)="helloUser()">Hello User</button>
    </header>
  `,
  styleUrls: ['./header.component.css']
})
export class HeaderComponent implements OnInit {
  /**
   * Initializes the component.
   */
  constructor() { }

  /**
   * Lifecycle hook that is called after the component is initialized.
   */
  ngOnInit(): void {
  }

  /**
   * Handles the 'hello user' button click event.
   */
  helloUser(): void {
    console.log('Hello User!');
    // Add additional logic here if needed
  }
}