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

  checkScreenWidth(): void {
    this.isMobileView = window.innerWidth <= 768; // Adjust breakpoint as needed
    if (this.isMobileView) {
      this.isCollapsed = true; // Initially collapse on mobile
    } else {
      this.isCollapsed = false; // Ensure it's expanded on larger screens
    }
  }

  // Close sidebar when clicking outside on mobile view
  @HostListener('document:click', ['$event'])
  clickout(event: Event) {
    if (this.isMobileView && !this.isCollapsed) {
      if (!this.el.nativeElement.contains(event.target)) {
        this.isCollapsed = true;
      }
    }
  }
}