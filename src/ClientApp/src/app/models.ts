export interface Patient {
  id: number;
  firstName: string;
  lastName: string;
  dateOfBirth: string;
  preferredLanguage: string;
  primaryProviderName: string;
  isActive: boolean;
}

export interface Appointment {
  id: number;
  patientId: number;
  providerId: number;
  startTime: string;
  endTime: string;
  visitType: string;
  status: number;
  notes?: string;
}
