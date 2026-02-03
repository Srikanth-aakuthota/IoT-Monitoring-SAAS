import { Component, OnInit } from '@angular/core';
import { CommonModule } from '@angular/common';

interface DashboardSummary {
  totalDevices: number;
  onlineDevices: number;
  offlineDevices: number;
  recentAlerts: any[];
}

@Component({
  selector: 'app-dashboard',
  templateUrl: './dashboard.component.html',
  styleUrls: ['./dashboard.component.scss'],
  standalone: true,
  imports: [CommonModule]
})
export class DashboardComponent implements OnInit {
  summary: DashboardSummary | null = null;
  loading = false;
  error: string | null = null;

  constructor() {}

  ngOnInit(): void {
    this.loadDashboard();
  }

  loadDashboard(): void {
    // Mock data for now
    this.summary = {
      totalDevices: 42,
      onlineDevices: 38,
      offlineDevices: 4,
      recentAlerts: []
    };
  }
}
