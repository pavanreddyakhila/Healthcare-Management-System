import { Component } from '@angular/core';
import { CommonModule } from '@angular/common';

@Component({
  selector: 'patients',
  standalone: true,
  imports: [CommonModule],
  templateUrl: './patients.component.html',
  styleUrls: ['./patients.component.scss']
})
export class PatientsComponent {
  patients = [
    { id: 1, name: 'John Doe', age: 30 },
    { id: 2, name: 'Jane Doe', age: 28 }
  ];
}
