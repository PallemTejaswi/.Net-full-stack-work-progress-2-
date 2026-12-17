
import { Component } from '@angular/core';
import { CommonModule } from '@angular/common';

@Component({
  selector: 'app-employee-dashboard',
  standalone: true,
  imports: [CommonModule],
  templateUrl: './employee-dashboard.html',
  styleUrl: './employee-dashboard.css'
})
export class EmployeeDashboard {

  employee = {
    id: 1,
    name: 'Rahul Kumar',
    email: 'employee@gmail.com',
    department: 'Information Technology',
    designation: 'Software Developer',
    joiningDate: '10-06-2025'
  };

  tasks = [
    {
      id: 1,
      title: 'Complete Angular Project',
      description: 'Develop employee management application',
      status: 'Completed'
    },
    {
      id: 2,
      title: 'Database Management',
      description: 'Work on employee database',
      status: 'In Progress'
    },
    {
      id: 3,
      title: 'Testing Application',
      description: 'Test login and registration modules',
      status: 'Pending'
    },
    {
      id: 4,
      title: 'Prepare Project Report',
      description: 'Prepare project documentation',
      status: 'Pending'
    }
  ];

}
