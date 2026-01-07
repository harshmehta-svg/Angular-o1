import { Component, OnInit, OnDestroy, HostListener, ElementRef } from '@angular/core';
import { Subject } from 'rxjs';
import { takeUntil } from 'rxjs/operators';

@Component({
  selector: 'app-sidebar',
  templateUrl: './sidebar.component.html',
  styleUrls: ['./sidebar.component.css']
})
export class SidebarComponent implements OnInit, OnDestroy {
  isCollapsed = false;
  private unsubscribe$ = new Subject<void>();
  isMobileView = false;

  constructor(private el: ElementRef) { }

  ngOnInit(): void {
    this.checkScreenWidth();
    this.onResize();
  }

  ngOnDestroy(): void {
    this.unsubscribe$.next();
    this.unsubscribe$.complete();
  }

  toggleSidebar(): void {
    this.isCollapsed = !this.isCollapsed;
  }

  @HostListener('window:resize', ['$event'])
  onResize(event?: any) {
    this.checkScreenWidth();
  }

  private checkScreenWidth(): void {
    this.isMobileView = window.innerWidth <= 768; // Adjust breakpoint as needed
    if (this.isMobileView) {
      this.isCollapsed = true; // Collapse on mobile by default
    } else {
      this.isCollapsed = false; // Ensure expanded on larger screens
    }
  }

  // Example of handling clicks outside the sidebar (optional)
  @HostListener('document:click', ['$event'])
  clickout(event: any) {
    if (this.isMobileView && !this.el.nativeElement.contains(event.target)) {
      // Collapse the sidebar if clicked outside on mobile
      // This is optional and depends on the desired behavior
      // this.isCollapsed = true;
    }
  }
}