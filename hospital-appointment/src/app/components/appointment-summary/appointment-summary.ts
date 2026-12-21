
import { Component, Input } from '@angular/core';

import { Appointment } from '../../models/appointment';

@Component({
  selector: 'app-appointment-summary',
  standalone: true,
  imports: [],
  templateUrl: './appointment-summary.html',
  styleUrl: './appointment-summary.css'
})
export class AppointmentSummary {

  @Input() appointments: Appointment[] = [];

  get totalAppointments(): number {
    return this.appointments.length;
  }

  get confirmedAppointments(): number {
    return this.appointments.filter(
      appointment => appointment.status === 'Confirmed'
    ).length;
  }

  get cancelledAppointments(): number {
    return this.appointments.filter(
      appointment => appointment.status === 'Cancelled'
    ).length;
  }

}
