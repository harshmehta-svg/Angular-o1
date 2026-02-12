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
      background-color: #f0f0f0;
      padding: 1rem;
      text-align: center;
    }
  `]
})
export class HeaderComponent { }