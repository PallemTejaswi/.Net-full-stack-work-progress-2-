
import { Component, Input, Output, EventEmitter } from '@angular/core';
import { NgClass } from '@angular/common';
import { Appointment } from '../../models/appointment';

@Component({
  selector: 'app-appointment-card',
  standalone: true,
  imports: [NgClass],
  templateUrl: './appointment-card.html',
  styleUrl: './appointment-card.css'
})
export class AppointmentCard {

  @Input() appointment!: Appointment;

  @Output() cancelled = new EventEmitter<number>();

  cancelAppointment() {
    this.cancelled.emit(this.appointment.id);
  }

}
