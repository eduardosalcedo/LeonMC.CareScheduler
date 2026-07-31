import { Component } from '@angular/core';
import { Patient } from './models';

@Component({
  selector: 'app-root',
  templateUrl: './app.component.html',
})
export class AppComponent {
  title = 'Care Scheduler (Training Sample — Synthetic Data Only)';
  selectedPatient: Patient | null = null;

  onPatientSelected(patient: Patient): void {
    this.selectedPatient = patient;
  }
}
