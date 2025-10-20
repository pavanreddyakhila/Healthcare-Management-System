import { Component } from '@angular/core';
import { CommonModule } from '@angular/common';

@Component({
  selector: 'appointments',
  standalone: true,
  imports: [CommonModule],
  templateUrl: './appointments.component.html',
  styleUrls: ['./appointments.component.scss']
})
export class AppointmentsComponent {
  appointments = [
    { id: 1, patient: 'John Doe', doctor: 'Dr. Smith', date: '2025-10-21' },
    { id: 2, patient: 'Jane Doe', doctor: 'Dr. Adams', date: '2025-10-22' }
  ];
}
