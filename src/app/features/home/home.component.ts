import { Component, OnInit } from '@angular/core';

@Component({
  selector: 'app-home',
  template: `
    <section class="home">
      <h1>Home</h1>
      <p>Welcome to the Home page.</p>
    </section>
  `,
  styles: [`
    .home { 
      padding: 20px; 
      font-family: Arial, sans-serif; 
    }
  `]
})
export class HomeComponent implements OnInit {

  constructor() { }

  ngOnInit(): void {
  }

}