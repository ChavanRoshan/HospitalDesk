
import { Component } from '@angular/core';
import { Dashboard } from './dashboard/dashboard';
import { AdmissionForm } from './admission-form/admission-form';

@Component({
  selector: 'app-root',
  standalone: true,
  imports: [Dashboard,AdmissionForm],
  template: `
    <app-dashboard></app-dashboard>
    <app-admission-form></app-admission-form>
  `,
  styleUrl: './app.css'
})
export class App {
}
