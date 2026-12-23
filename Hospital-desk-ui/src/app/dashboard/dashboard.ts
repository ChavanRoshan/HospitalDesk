
import { Component, OnInit, signal } from '@angular/core';
import { DashboardService, DashboardResponse } from '../services/dashboard';

@Component({
  selector: 'app-dashboard',
  standalone: true,
  imports: [],
  templateUrl: './dashboard.html',
  styleUrl: './dashboard.css'
})
export class Dashboard implements OnInit {

  dashboardData = signal<DashboardResponse> ( {
    totalClaims: 0,
    approvedClaims: 0,
    inProcessClaims: 0,
    rejectedClaims: 0
  });

  constructor(private dashboardService: DashboardService) {}

  ngOnInit(): void {

    this.dashboardService.getDashboardData().subscribe({
    //  next: (data) => {
    //    this.dashboardData = data;
    // },
      next: (data) => {
 console.log('API Response:', data);

  
 this.dashboardData.set(data);
 //console.log(this.dashboardData);


},
      error: (error) => {
        console.error('Dashboard API Error:', error);
      }
    });

  }
}

