import { Component, OnInit } from '@angular/core';
import { CommonModule } from '@angular/common';
import { ActivatedRoute, RouterLink } from '@angular/router';
import { StudentCard } from '../student-card/student-card';
import { Student } from '../models/student';
import { STUDENTS } from '../data/students-data';

@Component({
  selector: 'app-students',
  standalone: true,
  imports: [CommonModule, StudentCard, RouterLink],
  templateUrl: './students.html',
  styleUrl: './students.css'
})
export class Students implements OnInit {

  students: Student[] = STUDENTS;
  filteredStudents: Student[] = STUDENTS;
  selectedDepartment = '';

  constructor(private route: ActivatedRoute) {}

  ngOnInit() {
    this.route.queryParamMap.subscribe(params => {

      this.selectedDepartment =
        params.get('department') || '';

      if (this.selectedDepartment) {
        this.filteredStudents = this.students.filter(
          student =>
            student.department === this.selectedDepartment
        );
      } else {
        this.filteredStudents = this.students;
      }

    });
  }
}
