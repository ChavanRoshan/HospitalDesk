
import { Component } from '@angular/core';
import { AdmissionService } from '../services/admission';
import { FormsModule } from '@angular/forms';
import { HttpClient } from '@angular/common/http';


@Component({
  selector: 'app-admission-form',
  standalone: true,
  imports: [FormsModule],
  templateUrl: './admission-form.html',
  styleUrl: './admission-form.css',
})
export class AdmissionForm {

  constructor(private admissionService: AdmissionService,
      private http: HttpClient
  ) { }
  patientName: string = '';
age: number = 0;
gender: string = '';
mobileNumber: string = '';

patientId: number = 0;
admissionDate: string = '';
roomNumber: string = '';
diagnosis: string = '';


submitAdmission(): void {

  const patient = {
    patientName: this.patientName,
    age: this.age,
    gender: this.gender,
    mobileNumber: this.mobileNumber
  };

  // First save patient
  this.http.post<any>(
    'https://localhost:7163/api/Patient',
    patient
  ).subscribe({

    next: (patientResponse) => {

      const admission = {
        patientId: patientResponse.patientId,
        admissionDate: this.admissionDate,
        roomNumber: this.roomNumber,
        diagnosis: this.diagnosis
      };

      // Then save admission
      this.admissionService.addAdmission(admission).subscribe({

        next: () => {
          alert('Patient admission saved successfully!');
        },

        error: (error) => {
          console.error(error);
          alert('Admission saving failed!');
        }

      });

    },

    error: (error) => {
      console.error(error);
      alert('Patient saving failed!');
    }

  });

}

}
