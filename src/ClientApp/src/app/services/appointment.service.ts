import { Injectable } from '@angular/core';
import { HttpClient } from '@angular/common/http';
import { Observable, catchError, of, tap } from 'rxjs';
import { Appointment } from '../models';

const API_BASE = 'https://localhost:5001/api';

@Injectable({ providedIn: 'root' })
export class AppointmentService {
  constructor(private http: HttpClient) {}

  getForPatient(patientId: number): Observable<Appointment[]> {
    return this.http.get<Appointment[]>(`${API_BASE}/appointments/patient/${patientId}`).pipe(
      tap(() => console.log('Fetched appointments for patient', patientId)),
      catchError((error) => {
        console.error('Failed to load appointments', error);
        return of([] as Appointment[]);
      })
    );
  }

  getForProvider(providerId: number): Observable<Appointment[]> {
    return this.http.get<Appointment[]>(`${API_BASE}/appointments/provider/${providerId}`).pipe(
      catchError((error) => {
        console.error('Failed to load provider appointments', error);
        return of([] as Appointment[]);
      })
    );
  }

  cancel(appointmentId: number): Observable<void> {
    return this.http.post<void>(`${API_BASE}/appointments/${appointmentId}/cancel`, {});
  }
}
