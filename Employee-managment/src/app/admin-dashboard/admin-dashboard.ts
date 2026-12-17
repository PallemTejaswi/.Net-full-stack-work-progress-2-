
import { Component } from '@angular/core';
import { CommonModule } from '@angular/common';

@Component({
  selector: 'app-admin-dashboard',
  standalone: true,
  imports: [CommonModule],
  templateUrl: './admin-dashboard.html',
  styleUrl: './admin-dashboard.css'
})
export class AdminDashboard {

  adminName = 'Admin';

  employees = [
    {
      id: 1,
      name: 'Rahul',
      email: 'rahul@gmail.com',
      department: 'IT',
      designation: 'Developer'
    },
    {
      id: 2,
      name: 'Priya',
      email: 'priya@gmail.com',
      department: 'HR',
      designation: 'HR Manager'
    },
    {
      id: 3,
      name: 'Kiran',
      email: 'kiran@gmail.com',
      department: 'Finance',
      designation: 'Accountant'
    },
    {
      id: 4,
      name: 'Sneha',
      email: 'sneha@gmail.com',
      department: 'IT',
      designation: 'Tester'
    },
    {
      id: 5,
      name: 'Arjun',
      email: 'arjun@gmail.com',
      department: 'Marketing',
      designation: 'Executive'
    }
  ];

  get totalEmployees(): number {
    return this.employees.length;
  }

  addEmployee() {
    const name = prompt('Enter employee name:');
    const email = prompt('Enter employee email:');
    const department = prompt('Enter department:');
    const designation = prompt('Enter designation:');

    if (name && email && department && designation) {
      this.employees.push({
        id: Date.now(),
        name,
        email,
        department,
        designation
      });
    }
  }

  editEmployee(employee: any) {
    const newName = prompt('Enter new employee name:', employee.name);

    if (newName && newName.trim()) {
      employee.name = newName.trim();
    }
  }

  deleteEmployee(id: number) {
    if (confirm('Are you sure you want to delete this employee?')) {
      this.employees = this.employees.filter(
        employee => employee.id !== id
      );
    }
  }
}
