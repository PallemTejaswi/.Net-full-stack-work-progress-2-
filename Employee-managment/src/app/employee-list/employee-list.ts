
import { Component } from '@angular/core';
import { CommonModule } from '@angular/common';

@Component({
  selector: 'app-employee-list',
  standalone: true,
  imports: [CommonModule],
  templateUrl: './employee-list.html',
  styleUrl: './employee-list.css'
})
export class EmployeeList {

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
    const name = prompt('Enter new name:', employee.name);

    if (name && name.trim()) {
      employee.name = name.trim();
    }
  }

  deleteEmployee(id: number) {
    if (confirm('Are you sure you want to delete?')) {
      this.employees = this.employees.filter(
        employee => employee.id !== id
      );
    }
  }

}
