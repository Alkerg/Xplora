import { Component } from '@angular/core';
import { AppNavbar } from '../../shared/app-navbar/app-navbar';

@Component({
  imports: [AppNavbar],
  selector: 'register-page',
  templateUrl: './register-page.html',
  host: { class: 'flex min-h-dvh flex-col' }
})
export class RegisterPage {


  onSubmit(){

  }


}
