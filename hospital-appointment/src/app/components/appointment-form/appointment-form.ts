
import {
  Component,
  ElementRef,
  EventEmitter,
  Output,
  ViewChild
} from '@angular/core';

import { FormsModule, NgForm } from '@angular/forms';
import { Appointment } from '../../models/appointment';

@Component({
  selector: 'app-appointment-form',
  standalone: true,
  imports: [FormsModule],
  templateUrl: './appointment-form.html',
  styleUrl: './appointment-form.css'
})
export class AppointmentForm {

  @Output() appointmentBooked = new EventEmitter<Appointment>();

  @ViewChild('appointmentNgForm')
  appointmentNgForm!: NgForm;

  @ViewChild('patientNameInput')
  patientNameInput!: ElementRef<HTMLInputElement>;

  termsAccepted: boolean = false;

  appointment: Appointment = this.createEmptyAppointment();

  departments: string[] = [
    'General Medicine',
    'Cardiology',
    'Dermatology',
    'Orthopedics',
    'Neurology'
  ];

  doctors: { [key: string]: string[] } = {
    'General Medicine': ['Dr. Ravi', 'Dr. Suresh'],
    'Cardiology': ['Dr. Kumar', 'Dr. Priya'],
    'Dermatology': ['Dr. Anjali', 'Dr. Meena'],
    'Orthopedics': ['Dr. Rajesh', 'Dr. Arjun'],
    'Neurology': ['Dr. Sharma', 'Dr. Kiran']
  };

  availableDoctors: string[] = [];

  minDate: string = this.getTodayDate();

  getTodayDate(): string {
    const today = new Date();
    const year = today.getFullYear();
    const month = String(today.getMonth() + 1).padStart(2, '0');
    const day = String(today.getDate()).padStart(2, '0');

    return `${year}-${month}-${day}`;
  }

  createEmptyAppointment(): Appointment {
    return {
      id: 0,
      patientName: '',
      email: '',
      phone: '',
      age: 0,
      gender: '',
      department: '',
      doctorName: '',
      appointmentDate: '',
      appointmentTime: '',
      reason: '',
      status: 'Confirmed'
    };
  }

  updateDoctors() {
    this.availableDoctors =
      this.doctors[this.appointment.department] || [];

    this.appointment.doctorName = '';
  }

  submitAppointment() {

    this.appointmentBooked.emit({
      ...this.appointment
    });

    this.resetAppointmentForm();
  }

  resetAppointmentForm() {

    this.appointment = this.createEmptyAppointment();

    this.availableDoctors = [];

    this.termsAccepted = false;

    if (this.appointmentNgForm) {
      this.appointmentNgForm.resetForm();
    }
  }

  focusPatientName() {
    this.patientNameInput?.nativeElement.focus();
  }

}
