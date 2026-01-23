import { Component, OnInit } from '@angular/core';

@Component({
  selector: 'app-root',
  template: `
    <div class="app-container">
      <aside class="sidebar">
        <div class="sidebar-header">
          <h2>Menu</h2>
        </div>
        <nav>
          <ul>
            <li><a href="#">Dashboard</a></li>
            <li><a href="#">Products</a></li>
            <li><a href="#">Customers</a></li>
            <li><a href="#">Orders</a></li>
            <li><a href="#">Settings</a></li>
          </ul>
        </nav>
      </aside>
      <main class="main-content">
        <header>
          <h1>Welcome to the Application</h1>
        </header>
        <section class="content-area">
          <p>This is the main content area of the application.</p>
        </section>
        <footer>
          <p>&copy; 2024 My Application</p>
        </footer>
      </main>
    </div>
  `,
  styleUrls: ['./app.component.css']
})
export class AppComponent implements OnInit {
  title = 'Angular-o1';

  ngOnInit(): void {
    // Initialization logic here, if needed.
  }
}