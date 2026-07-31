import { Component, EventEmitter, OnInit, Output } from '@angular/core';
import { Patient } from '../models';
import { PatientService } from '../services/patient.service';

@Component({
  selector: 'app-patient-list',
  templateUrl: './patient-list.component.html',
})
export class PatientListComponent implements OnInit {
  patients: Patient[] = [];
  loading = true;
  selectedPatientId: number | null = null;

  @Output() patientSelected = new EventEmitter<Patient>();

  constructor(private patientService: PatientService) {}

  ngOnInit(): void {
    this.patientService.getAll().subscribe((patients) => {
      this.patients = patients;
      this.loading = false;
      // default to the first patient so the appointment list has something to show
      if (patients.length > 0) {
        this.select(patients[0]);
      }
    });
  }

  select(patient: Patient): void {
    this.selectedPatientId = patient.id;
    this.patientSelected.emit(patient);
  }
}
