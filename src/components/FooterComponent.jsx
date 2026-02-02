import { Component, OnInit } from '@angular/core';

/**
 * Footer component for the Angular-o1 project.
 */
@Component({
  selector: 'app-footer',
  template: `
    <footer>
      <div class="container">
        <div class="row">
          <div class="col-md-6">
            <p>&copy; 2024 Angular-o1 Project. All rights reserved.</p>
          </div>
          <div class="col-md-6 text-right">
            <ul class="list-inline">
              <li><a href="#">About</a></li>
              <li><a href="#">Contact</a></li>
              <li><a href="#">Terms of Service</a></li>
            </ul>
          </div>
        </div>
      </div>
    </footer>
  `
})
export class FooterComponent implements OnInit {

  /**
   * Constructor for the FooterComponent.
   */
  constructor() { }

  /**
   * Lifecycle hook that is called after the component is initialized.
   */
  ngOnInit(): void {
  }

}