import { Component } from '@angular/core';

@Component({
  selector: 'app-header',
  template: `
    <header>
      <button>V-Home</button>
      <!-- existing template content -->
    </header>
  `,
  styles: [`
    header {
      display: flex;
      justify-content: space-between;
      align-items: center;
      padding: 1rem;
      background-color: #f0f0f0;
      border-bottom: 1px solid #ddd;
    }
  `]
})
export class HeaderComponent { }