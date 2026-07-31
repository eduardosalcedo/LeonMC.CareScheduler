import { Component, Input, OnChanges, SimpleChanges } from '@angular/core';
import { Appointment, Patient } from '../models';
import { AppointmentService } from '../services/appointment.service';

// Mirrors the AppointmentStatus enum in src/Api/Models/Appointment.cs
const STATUS_LABELS: Record<number, string> = {
  0: 'Scheduled',
  1: 'Confirmed',
  2: 'Checked In',
  3: 'Completed',
  4: 'Cancelled',
  5: 'No Show',
};

@Component({
  selector: 'app-appointment-list',
  templateUrl: './appointment-list.component.html',
})
export class AppointmentListComponent implements OnChanges {
  @Input() patient: Patient | null = null;

  appointments: Appointment[] = [];
  loading = false;
  statusLabels = STATUS_LABELS;

  constructor(private appointmentService: AppointmentService) {}

  ngOnChanges(changes: SimpleChanges): void {
    if (changes['patient'] && this.patient) {
      this.loadAppointments(this.patient.id);
    }
  }

  private loadAppointments(patientId: number): void {
    this.loading = true;
    this.appointmentService.getForPatient(patientId).subscribe((appointments) => {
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
