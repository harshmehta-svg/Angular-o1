import { Component, OnInit } from '@angular/core';
import { Router, NavigationEnd } from '@angular/router';
import { filter } from 'rxjs/operators';

interface MenuItem {
  label: string;
  link: string;
  icon?: string; // Optional icon class (e.g., Font Awesome)
  children?: MenuItem[]; // Optional nested menu items
}

@Component({
  selector: 'app-sidebar',
  templateUrl: './sidebar.component.html',
  styleUrls: ['./sidebar.component.css']
})
export class SidebarComponent implements OnInit {
  menuItems: MenuItem[] = [
    { label: 'Dashboard', link: '/dashboard', icon: 'fas fa-tachometer-alt' },
    {
      label: 'Management',
      icon: 'fas fa-cog',
      children: [
        { label: 'Users', link: '/management/users', icon: 'fas fa-users' },
        { label: 'Products', link: '/management/products', icon: 'fas fa-box' },
        { label: 'Orders', link: '/management/orders', icon: 'fas fa-shopping-cart' }
      ]
    },
    { label: 'Reports', link: '/reports', icon: 'fas fa-chart-bar' },
    { label: 'Settings', link: '/settings', icon: 'fas fa-wrench' }
  ];

  isCollapsed = false; // Initially expanded
  activeLink: string = '';

  constructor(private router: Router) { }

  ngOnInit(): void {
    // Subscribe to router events to update the active link
    this.router.events.pipe(
      filter(event => event instanceof NavigationEnd)
    ).subscribe((event: any) => {
      this.activeLink = event.url;
    });
  }

  toggleSidebar(): void {
    this.isCollapsed = !this.isCollapsed;
  }

  isActive(item: MenuItem): boolean {
    if (item.link) {
      return this.activeLink === item.link;
    } else if (item.children) {
      return item.children.some(child => this.isActive(child));
    }
    return false;
  }

  isChildActive(child: MenuItem): boolean {
    return this.activeLink === child.link;
  }

  // Method to handle link clicks and update active state
  onLinkClicked(item: MenuItem): void {
    if (item.link) {
      this.activeLink = item.link;
    }
  }
}