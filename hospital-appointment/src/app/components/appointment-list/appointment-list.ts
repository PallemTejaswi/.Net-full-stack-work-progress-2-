
import { Component, Input, Output, EventEmitter } from '@angular/core';
import { FormsModule } from '@angular/forms';

import { Appointment } from '../../models/appointment';
import { AppointmentCard } from '../appointment-card/appointment-card';

@Component({
  selector: 'app-appointment-list',
  standalone: true,
  imports: [FormsModule, AppointmentCard],
  templateUrl: './appointment-list.html',
  styleUrl: './appointment-list.css'
})
export class AppointmentList {

  @Input() appointments: Appointment[] = [];

  @Output() appointmentCancelled = new EventEmitter<number>();

  searchName: string = '';

  selectedDepartment: string = '';

  departments: string[] = [
    'General Medicine',
    'Cardiology',
    'Dermatology',
    'Orthopedics',
    'Neurology'
  ];

  get filteredAppointments(): Appointment[] {
    return this.appointments.filter(appointment => {

      const nameMatch = appointment.patientName
        .toLowerCase()
        .includes(this.searchName.toLowerCase());

      const departmentMatch =
        this.selectedDepartment === '' ||
        appointment.department === this.selectedDepartment;

      return nameMatch && departmentMatch;

    });
  }

  cancelAppointment(id: number) {
    this.appointmentCancelled.emit(id);
  }

}
