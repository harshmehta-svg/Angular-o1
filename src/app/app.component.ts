import { Component, OnInit } from '@angular/core';
import { Router } from '@angular/router';
import { BreakpointObserver, Breakpoints } from '@angular/cdk/layout';
import { Observable } from 'rxjs';
import { map, shareReplay } from 'rxjs/operators';

@Component({
  selector: 'app-root',
  templateUrl: './app.component.html',
  styleUrls: ['./app.component.css']
})
export class AppComponent implements OnInit {
  title = 'my-app';

  isHandset$: Observable<boolean> = this.breakpointObserver.observe(Breakpoints.Handset)
    .pipe(
      map(result => result.matches),
      shareReplay()
    );

  constructor(private router: Router, private breakpointObserver: BreakpointObserver) {}

  ngOnInit(): void {
    // Initialization logic here, if needed.  For example, fetching initial data.
  }

  goToHome() {
    this.router.navigate(['/']).catch(error => {
      console.error("Navigation to home failed:", error);
      // Optionally, display an error message to the user.
    });
  }

  goToAbout() {
    this.router.navigate(['/about']).catch(error => {
      console.error("Navigation to about failed:", error);
    });
  }

  goToContact() {
    this.router.navigate(['/contact']).catch(error => {
      console.error("Navigation to contact failed:", error);
    });
  }
}