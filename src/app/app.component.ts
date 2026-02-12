// src/app/app.component.ts
import { Component, OnInit } from '@angular/core';
import { Router } from '@angular/router';

@Component({
  selector: 'app-root',
  templateUrl: './app.component.html',
  styleUrls: ['./app.component.css']
})
export class AppComponent implements OnInit {
  title = 'Angular-o1';

  constructor(private router: Router) { }

  ngOnInit(): void {
  }

  onVHomeClick(): void {
    console.log('V-Home button clicked');
    // Navigate to home route
    this.router.navigate(['/home']);
  }
}