import { Injectable } from '@angular/core';
import { HttpClient } from '@angular/common/http';
import { Observable, catchError, of, tap } from 'rxjs';
import { Patient } from '../models';

const API_BASE = 'https://localhost:5001/api';

// TRAINING NOTE (capstone task): the error-handling block in getAll() below is
// duplicated almost exactly in AppointmentService.getForPatient(). A good capstone
// task is extracting a small shared "handleApiError" helper used by both services.
@Injectable({ providedIn: 'root' })
export class PatientService {
  constructor(private http: HttpClient) {}

  getAll(): Observable<Patient[]> {
    return this.http.get<Patient[]>(`${API_BASE}/patients`).pipe(
      tap(() => console.log('Fetched patients')),
      catchError((error) => {
        console.error('Failed to load patients', error);
        return of([] as Patient[]);
      })
    );
  }

  getById(id: number): Observable<Patient | null> {
    return this.http.get<Patient>(`${API_BASE}/patients/${id}`).pipe(
      catchError((error) => {
        console.error(`Failed to load patient ${id}`, error);
        return of(null);
      })
    );
  }
}
