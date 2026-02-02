import { Component, OnInit } from '@angular/core';
import { Router } from '@angular/router';

@Component({
  selector: 'app-footer',
  template: `
    <footer class="footer">
      <div class="container">
        <div class="row">
          <div class="col-md-12 text-center">
            <button class="btn btn-primary home-button" (click)="goToHome()">Home</button>
            <p class="footer-text">&copy; {{ currentYear }} My App. All rights reserved.</p>
          </div>
        </div>
      </div>
    </footer>
  `,
  styles: [`
    .footer {
      background-color: #f8f9fa;
      padding: 20px 0;
      margin-top: 20px;
    }

    .footer-text {
      font-size: 0.8rem;
      color: #555;
    }

    .home-button {
      margin-right: 10px;
    }
  `]
})
export class FooterComponent implements OnInit {
  currentYear: number = new Date().getFullYear();

  constructor(private router: Router) { }

  ngOnInit(): void {
    // Initialization logic here, if needed.
  }

  goToHome(): void {
    // Navigate to the home page.
    this.router.navigate(['/']);
  }
}