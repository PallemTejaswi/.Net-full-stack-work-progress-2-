
import { Component } from '@angular/core';
import { CommonModule } from '@angular/common';

@Component({
  selector: 'app-header',
  standalone: true,
  imports: [CommonModule],
  templateUrl: './header.html',
  styleUrl: './header.css'
})
export class Header {

  languages: string[] = [
    'All Languages',
    'Telugu',
    'Tamil',
    'Hindi',
    'Malayalam',
    'English'
  ];

}
