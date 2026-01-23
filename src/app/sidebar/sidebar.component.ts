import { Component, OnInit } from '@angular/core';

@Component({
  selector: 'app-sidebar',
  templateUrl: './sidebar.component.html',
  styleUrls: ['./sidebar.component.css']
})
export class SidebarComponent implements OnInit {

  menuItems: { label: string; icon: string; route: string }[] = [];
  isExpanded: boolean = true; // Initially expanded

  constructor() { }

  ngOnInit(): void {
    this.menuItems = [
      { label: 'Dashboard', icon: 'home', route: '/dashboard' },
      { label: 'Products', icon: 'shopping_cart', route: '/products' },
      { label: 'Orders', icon: 'list_alt', route: '/orders' },
      { label: 'Customers', icon: 'people', route: '/customers' },
      { label: 'Settings', icon: 'settings', route: '/settings' }
    ];
  }

  toggleSidebar(): void {
    this.isExpanded = !this.isExpanded;
  }

  // Method to handle menu item clicks (navigation)
  navigateTo(route: string): void {
    // Implement navigation logic here, e.g., using Router
    console.log(`Navigating to: ${route}`);
    // Example using Angular Router (import Router from @angular/router):
    // this.router.navigate([route]);
  }

}