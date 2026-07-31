import { Component, OnInit } from '@angular/core';
import { Appointment } from '../models';
import { AppointmentService } from '../services/appointment.service';

@Component({
  selector: 'app-appointment-list',
  templateUrl: './appointment-list.component.html',
})
export class AppointmentListComponent implements OnInit {
  appointments: Appointment[] = [];
  loading = true;
  patientId = 1; // training sample: hardcoded for demo purposes

  constructor(private appointmentService: AppointmentService) {}

  ngOnInit(): void {
    this.appointmentService.getForPatient(this.patientId).subscribe((appointments) => {
      this.appointments = appointments;
      this.loading = false;
    });
  }

  cancel(appointmentId: number): void {
    this.appointmentService.cancel(appointmentId).subscribe(() => {
      this.appointments = this.appointments.filter((a) => a.id !== appointmentId);
    });
  }
}
