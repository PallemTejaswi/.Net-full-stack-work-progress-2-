
import { Injectable } from '@angular/core';

@Injectable({
  providedIn: 'root'
})
export class Auth {

  // Static login credentials
  private users = [
    {
      email: 'admin@gmail.com',
      password: 'Admin@123',
      role: 'ADMIN',
      name: 'Admin'
    },
    {
      email: 'employee@gmail.com',
      password: 'Employee@123',
      role: 'EMPLOYEE',
      name: 'Employee'
    }
  ];

  // Login function
  login(email: string, password: string): boolean {

    const user = this.users.find(
      u => u.email === email && u.password === password
    );

    if (user) {
      localStorage.setItem('user', JSON.stringify(user));
      return true;
    }

    return false;
  }

  // Get logged-in user
  getUser() {
    const user = localStorage.getItem('user');
    return user ? JSON.parse(user) : null;
  }

  // Check login status
  isLoggedIn(): boolean {
    return this.getUser() !== null;
  }

  // Get user role
  getRole(): string | null {
    return this.getUser()?.role || null;
  }

  // Logout function
  logout(): void {
    localStorage.removeItem('user');
  }
}
