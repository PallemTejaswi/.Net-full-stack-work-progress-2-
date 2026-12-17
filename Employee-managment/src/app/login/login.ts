
import { Component } from '@angular/core';
import { FormsModule } from '@angular/forms';
import { CommonModule } from '@angular/common';
import { Router } from '@angular/router';
import { Auth } from '../services/auth';

@Component({
  selector: 'app-login',
  standalone: true,
  imports: [FormsModule, CommonModule],
  templateUrl: './login.html',
  styleUrl: './login.css'
})
export class Login {

  email = '';
  password = '';
  errorMessage = '';

  constructor(
    private auth: Auth,
    private router: Router
  ) {}

  login() {

    const success = this.auth.login(
      this.email,
      this.password
    );

    if (success) {

      const role = this.auth.getRole();

      if (role === 'ADMIN') {
        this.router.navigate(['/admin/dashboard']);
      }
      else if (role === 'EMPLOYEE') {
        this.router.navigate(['/employee/dashboard']);
      }

    }
    else {
      this.errorMessage = 'Invalid Email or Password!';
    }
  }
}
