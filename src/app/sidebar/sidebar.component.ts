import { Component, OnInit, OnDestroy } from '@angular/core';
import { Router, NavigationEnd } from '@angular/router';
import { Subscription } from 'rxjs';
import { filter } from 'rxjs/operators';

interface SidebarItem {
  label: string;
  icon: string;
  route: string;
  active: boolean;
}

@Component({
  selector: 'app-sidebar',
  templateUrl: './sidebar.component.html',
  styleUrls: ['./sidebar.component.css']
})
export class SidebarComponent implements OnInit, OnDestroy {

  sidebarItems: SidebarItem[] = [];
  private routerSubscription: Subscription | undefined;

  constructor(private router: Router) { }

  ngOnInit(): void {
    this.sidebarItems = [
      { label: 'Dashboard', icon: 'home', route: '/dashboard', active: false },
      { label: 'Products', icon: 'shopping_cart', route: '/products', active: false },
      { label: 'Orders', icon: 'list_alt', route: '/orders', active: false },
      { label: 'Customers', icon: 'people', route: '/customers', active: false },
      { label: 'Settings', icon: 'settings', route: '/settings', active: false }
    ];

    // Subscribe to router events to update active state
    this.routerSubscription = this.router.events.pipe(
      filter(event => event instanceof NavigationEnd)
    ).subscribe((event) => {
      this.updateActiveState((event as NavigationEnd).url);
    });

    // Initial update of active state
    this.updateActiveState(this.router.url);
  }

  ngOnDestroy(): void {
    if (this.routerSubscription) {
      this.routerSubscription.unsubscribe();
    }
  }

  updateActiveState(url: string): void {
    this.sidebarItems.forEach(item => {
      item.active = url.startsWith(item.route);
    });
  }

  navigateTo(route: string): void {
    this.router.navigate([route]);
  }

}