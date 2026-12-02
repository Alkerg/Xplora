import { Component, inject } from '@angular/core';
import {MatButtonModule} from '@angular/material/button';
import {MatToolbarModule} from '@angular/material/toolbar';
import { Router, RouterLink } from '@angular/router';
import { UserService } from '../../services/user.service';

@Component({
  imports: [MatToolbarModule, MatButtonModule, RouterLink],
  selector: 'app-navbar',
  styleUrl: './app-navbar.css',
  templateUrl: './app-navbar.html',
})
export class AppNavbar {
  userService = inject(UserService);
  router = inject(Router);

  logout(){
    this.userService.logout().subscribe({

      complete: () => this.router.navigate(['/login']),
      error: () => {
        this.userService.currentUser.set(null);
        this.router.navigate(['/login']);
      }

    });
  }
}
