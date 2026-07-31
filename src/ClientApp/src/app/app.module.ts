import { NgModule } from '@angular/core';
import { BrowserModule } from '@angular/platform-browser';
import { HttpClientModule } from '@angular/common/http';
import { FormsModule } from '@angular/forms';

import { AppComponent } from './app.component';
import { AppointmentListComponent } from './appointments/appointment-list.component';
import { PatientListComponent } from './patients/patient-list.component';

@NgModule({
  declarations: [
    AppComponent,
    AppointmentListComponent,
    PatientListComponent,
  ],
  imports: [
    BrowserModule,
    HttpClientModule,
    FormsModule,
  ],
  providers: [],
  bootstrap: [AppComponent],
})
export class AppModule { }
