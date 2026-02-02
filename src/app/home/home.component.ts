import { Component, OnInit } from '@angular/core';
import { Router } from '@angular/router';

@Component({
  selector: 'app-home',
  templateUrl: './home.component.html',
  styleUrls: ['./home.component.css']
})
export class HomeComponent implements OnInit {

  constructor(private router: Router) { }

  ngOnInit(): void {
    // Initialization logic can be added here if needed.
  }

  // Example function to navigate to another route.  This is not directly related to the footer navigation,
  // but demonstrates how to use the router.  Remove if not needed.
  navigateTo(route: string): void {
    this.router.navigate([route]);
  }

}