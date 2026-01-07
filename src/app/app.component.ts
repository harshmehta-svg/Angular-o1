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
    // Initialization logic here, if needed.  For example, checking local storage
    // for a previously saved sidebar state.
    const storedState = localStorage.getItem('sidebarState');
    if (storedState) {
      this.isSidebarCollapsed = storedState === 'collapsed';
    }
  }

  toggleSidebar(): void {
    this.isSidebarCollapsed = !this.isSidebarCollapsed;
    // Save the sidebar state to local storage for persistence.
    localStorage.setItem('sidebarState', this.isSidebarCollapsed ? 'collapsed' : 'expanded');
  }

  get sidebarWidth(): string {
    return this.isSidebarCollapsed ? '60px' : '250px'; // Adjust values as needed
  }

  get contentMargin(): string {
    return this.isSidebarCollapsed ? '60px' : '250px'; // Adjust values as needed
  }
}