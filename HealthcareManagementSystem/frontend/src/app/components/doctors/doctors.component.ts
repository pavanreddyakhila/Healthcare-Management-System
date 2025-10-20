import { Component } from '@angular/core';
import { CommonModule } from '@angular/common';

@Component({
  selector: 'doctors',
  standalone: true,
  imports: [CommonModule],
  templateUrl: './doctors.component.html',
  styleUrls: ['./doctors.component.scss']
})
export class DoctorsComponent {
  doctors = [
    { id: 1, name: 'Dr. Smith', specialization: 'Cardiology' },
    { id: 2, name: 'Dr. Adams', specialization: 'Neurology' }
  ];
}
