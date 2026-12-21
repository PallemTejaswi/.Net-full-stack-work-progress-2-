
import { Component, ViewChild } from '@angular/core';

import { Appointment } from '../../models/appointment';
import { AppointmentForm } from '../appointment-form/appointment-form';
import { AppointmentList } from '../appointment-list/appointment-list';
import { AppointmentSummary } from '../appointment-summary/appointment-summary';

@Component({
  selector: 'app-appointments',
  standalone: true,
  imports: [
    AppointmentForm,
    AppointmentList,
    AppointmentSummary
  ],
  templateUrl: './appointments.html',
  styleUrl: './appointments.css'
})
export class Appointments {

  appointments: Appointment[] = [];

  @ViewChild(AppointmentForm)
  appointmentForm!: AppointmentForm;

  addAppointment(appointment: Appointment) {

    const newAppointment: Appointment = {
      ...appointment,
      id: Date.now(),
      status: 'Confirmed'
    };

    this.appointments = [...this.appointments, newAppointment];
  }

  cancelAppointment(id: number) {

    this.appointments = this.appointments.map(appointment => {

      if (appointment.id === id) {
        return {
          ...appointment,
          status: 'Cancelled'
        };
      }

      return appointment;

    });
  }

  clearAppointmentForm() {
    this.appointmentForm?.resetAppointmentForm();
  }

  focusPatientName() {
    this.appointmentForm?.focusPatientName();
  }

}
