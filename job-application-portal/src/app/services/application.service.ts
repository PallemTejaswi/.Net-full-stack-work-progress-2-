
import { Injectable } from '@angular/core';
import { Application } from '../models/application.model';

@Injectable({
  providedIn: 'root'
})
export class ApplicationService {

  private applications: Application[] = [];

  private nextId = 1;

  // Add new application
  addApplication(application: Omit<Application, 'id'>): Application {

    const newApplication: Application = {
      ...application,
      id: this.nextId++
    };

    this.applications.push(newApplication);

    return newApplication;
  }

  // Get all applications
  getAllApplications(): Application[] {
    return [...this.applications];
  }

  // Get application by ID
  getApplicationById(id: number): Application | undefined {

    return this.applications.find(
      application => application.id === id
    );

  }

  // Delete application
  deleteApplication(id: number): void {

    this.applications = this.applications.filter(
      application => application.id !== id
    );

  }

}
