import { Component, OnInit } from '@angular/core';

@Component({
  selector: 'app-root',
  templateUrl: './app.component.html',
  styleUrls: ['./app.component.css']
})
export class AppComponent implements OnInit {
  title = 'Angular-o1';

  ngOnInit(): void {
    // Initialization logic here, if needed
  }

  onHomeVClick(): void {
    console.log('Home-v button clicked');
    // Implement navigation logic or other actions here
    // Example:
    // this.router.navigate(['/home']);
  }

  // Example of another method (remove if not needed)
  someOtherFunction(): void {
    // Some other logic
  }
}