
import { Component, Input } from '@angular/core';
import { CommonModule } from '@angular/common';
import { RouterLink } from '@angular/router';

import { Show } from '../../models/show';

@Component({
  selector: 'app-show-card',
  standalone: true,
  imports: [CommonModule, RouterLink],
  templateUrl: './show-card.html',
  styleUrl: './show-card.css'
})
export class ShowCard {
  @Input() show!: Show;
}
