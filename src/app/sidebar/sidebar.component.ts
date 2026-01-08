import { Component, OnInit, OnDestroy, HostBinding } from '@angular/core';
import { Subject } from 'rxjs';
import { takeUntil } from 'rxjs/operators';
import { SidebarService } from '../sidebar.service';
import { trigger, state, style, animate, transition } from '@angular/animations';

@Component({
  selector: 'app-sidebar',
  templateUrl: './sidebar.component.html',
  styleUrls: ['./sidebar.component.css'],
  animations: [
    trigger('slide', [
      state('true', style({ transform: 'translateX(0)' })),
      state('false', style({ transform: 'translateX(-100%)' })),
      transition('true => false', animate('300ms ease-in')),
      transition('false => true', animate('300ms ease-out'))
    ])
  ]
})
export class SidebarComponent implements OnInit, OnDestroy {
  @HostBinding('@slide') get slide() {
    return !this.isCollapsed;
  }

  isCollapsed = false;
  private unsubscribe$ = new Subject<void>();

  constructor(private sidebarService: SidebarService) { }

  ngOnInit(): void {
    this.sidebarService.isCollapsed$
      .pipe(takeUntil(this.unsubscribe$))
      .subscribe(collapsed => {
        this.isCollapsed = collapsed;
      });
  }

  toggleSidebar(): void {
    this.sidebarService.toggleSidebar();
  }

  ngOnDestroy(): void {
    this.unsubscribe$.next();
    this.unsubscribe$.complete();
  }
}