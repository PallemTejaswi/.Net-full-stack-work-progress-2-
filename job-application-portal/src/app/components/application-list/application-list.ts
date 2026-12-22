
import { Component, OnInit } from '@angular/core';
import { CommonModule } from '@angular/common';
import { RouterLink } from '@angular/router';
import { FormControl, ReactiveFormsModule } from '@angular/forms';

import { Application } from '../../models/application.model';
import { ApplicationService } from '../../services/application.service';

@Component({
  selector: 'app-application-list',
  standalone: true,
  imports: [CommonModule, RouterLink, ReactiveFormsModule],
  templateUrl: './application-list.html',
  styleUrl: './application-list.css'
})
export class ApplicationList implements OnInit {

  applications: Application[] = [];

  searchControl = new FormControl('');
  jobRoleControl = new FormControl('');

  constructor(private applicationService: ApplicationService) {}

  ngOnInit(): void {
    this.loadApplications();
  }

  loadApplications(): void {
    this.applications = this.applicationService.getAllApplications();
  }

  get jobRoles(): string[] {
    return [...new Set(
      this.applications.map(
        application => application.professionalInformation.jobRole
      )
    )];
  }

  get filteredApplications(): Application[] {

    const search = (this.searchControl.value || '').toLowerCase();
    const selectedRole = this.jobRoleControl.value || '';

    return this.applications.filter(application => {

      const name = application.personalInformation.fullName.toLowerCase();
      const email = application.personalInformation.email.toLowerCase();

      const matchesSearch =
        name.includes(search) || email.includes(search);

      const matchesRole =
        !selectedRole ||
        application.professionalInformation.jobRole === selectedRole;

      return matchesSearch && matchesRole;
    });
  }

  deleteApplication(id: number): void {

    const confirmDelete = confirm(
      'Are you sure you want to delete this application?'
    );

    if (confirmDelete) {
      this.applicationService.deleteApplication(id);
      this.loadApplications();
    }
  }
}
