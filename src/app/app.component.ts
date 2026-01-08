import { Component, OnInit } from '@angular/core';

@Component({
  selector: 'app-root',
  templateUrl: './app.component.html',
  styleUrls: ['./app.component.css']
})
export class AppComponent implements OnInit {
  title = 'Angular-o1';
  isSidebarCollapsed: boolean = false;

  ngOnInit(): void {
    // Initialization logic can be added here if needed.
  }

  toggleSidebar(): void {
    this.isSidebarCollapsed = !this.isSidebarCollapsed;
  }

  get sidebarWidth(): string {
    return this.isSidebarCollapsed ? '60px' : '250px'; // Adjust widths as needed
  }

  get contentMargin(): string {
    return this.isSidebarCollapsed ? '60px' : '250px'; // Adjust margins as needed
  }
}