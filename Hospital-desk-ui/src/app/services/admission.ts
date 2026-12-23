import { Injectable } from '@angular/core';
import { HttpClient } from '@angular/common/http';
import { Observable } from 'rxjs';

@Injectable({
  providedIn: 'root'
})
export class AdmissionService {

  private apiUrl = 'https://localhost:7163/api/Admissions';

  constructor(private http: HttpClient) { }

  addAdmission(admission: any): Observable<any> {
    return this.http.post(this.apiUrl, admission);
  }
}
