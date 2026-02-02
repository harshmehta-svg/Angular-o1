import { Component, OnInit } from '@angular/core';
import { Router } from '@angular/router';

@Component({
  selector: 'app-home',
  template: `
    <div class="home-container">
      <h1>Home Component</h1>
      <p>Welcome to the Home page!</p>
      <button (click)="navigateToHome()">Home Button</button>
      <footer>
        <button (click)="navigateToHome()">Home</button>
      </footer>
    </div>
  `,
  styles: [`
    .home-container {
      text-align: center;
      margin-top: 20px;
    }
    footer {
      position: fixed;
      bottom: 0;
      width: 100%;
      background-color: #f0f0f0;
      padding: 10px;
      text-align: center;
    }
  `]
})
export class HomeComponent implements OnInit {

  constructor(private router: Router) { }

  ngOnInit(): void {
  }

  navigateToHome(): void {
    this.router.navigate(['/home']);
  }

}