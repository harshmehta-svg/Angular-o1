import { Component, OnInit, OnDestroy, Renderer2, ElementRef } from '@angular/core';
import { Subject } from 'rxjs';
import { takeUntil } from 'rxjs/operators';

@Component({
  selector: 'app-sidebar',
  templateUrl: './sidebar.component.html',
  styleUrls: ['./sidebar.component.css']
})
export class SidebarComponent implements OnInit, OnDestroy {
  isCollapsed = false;
  private ngUnsubscribe: Subject<void> = new Subject<void>();

  constructor(private renderer: Renderer2, private el: ElementRef) {}

  ngOnInit() {
    // Initialize any necessary setup here.  For example, you might want to
    // check local storage for a previously saved sidebar state.
    const storedState = localStorage.getItem('sidebarState');
    if (storedState === 'collapsed') {
      this.isCollapsed = true;
    }

    // Example of listening for a global event (e.g., route change) to potentially
    // trigger a sidebar update.  This is just an example and may not be
    // necessary for all use cases.
    //
    // this.router.events.pipe(
    //   takeUntil(this.ngUnsubscribe)
    // ).subscribe(event => {
    //   if (event instanceof NavigationEnd) {
    //     // Example:  Collapse the sidebar on certain routes.
    //     if (event.url.includes('/login') || event.url.includes('/register')) {
    //       this.isCollapsed = true;
    //     }
    //   }
    // });
  }


  toggleSidebar() {
    this.isCollapsed = !this.isCollapsed;
    localStorage.setItem('sidebarState', this.isCollapsed ? 'collapsed' : 'expanded');

    // Add or remove a class to the host element to trigger CSS transitions.
    if (this.isCollapsed) {
      this.renderer.addClass(this.el.nativeElement, 'collapsed');
    } else {
      this.renderer.removeClass(this.el.nativeElement, 'collapsed');
    }
  }

  ngOnDestroy() {
    this.ngUnsubscribe.next();
    this.ngUnsubscribe.complete();
  }
}