import { Component, inject, signal } from '@angular/core';
import { Router } from '@angular/router';
import { AppNavbar } from '../../shared/app-navbar/app-navbar';
import { FormBuilder, FormGroup, Validators, ReactiveFormsModule} from '@angular/forms';
import { UserService } from '../../services/user.service';
import { UserRequest } from '../../interfaces/user.interface';

@Component({
  imports: [AppNavbar, ReactiveFormsModule],
  selector: 'login-page',
  templateUrl: './login-page.html',
  host: { class: 'flex min-h-dvh flex-col' }
})
export class LoginPage {

  fb = inject(FormBuilder);
  userService = inject(UserService);
  router = inject(Router);

  loginError = signal<string | null>(null);

  loginForm: FormGroup = this.fb.group({
    email: ['', [Validators.required, Validators.email]],
    password: ['', [Validators.required, Validators.minLength(6)]]
  });


  onSubmit(){
    if(this.loginForm.invalid){
      this.loginForm.markAllAsTouched();
      return;
    }

    const userCredentials: UserRequest = {
      email: this.loginForm.controls['email'].value,
      password: this.loginForm.controls['password'].value
    };

    this.loginError.set(null);

    this.userService.login(userCredentials).subscribe({
      next: () => this.router.navigate(['/dashboard']),
      error: () => this.loginError.set('Correo o contraseña incorrectos'),
    });
  }

}
