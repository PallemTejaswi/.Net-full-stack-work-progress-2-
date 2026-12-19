
import { Component, OnInit } from '@angular/core';
import { CommonModule } from '@angular/common';
import { ActivatedRoute, RouterLink } from '@angular/router';

import { ShowService } from '../../services/show';
import { Show } from '../../models/show';

import { RuntimeFormatPipe } from '../../pipes/runtime-format-pipe';
import { GenreFormatPipe } from '../../pipes/genre-format-pipe';
import { ShowStatusPipe } from '../../pipes/show-status-pipe';
import { RatingStatusPipe } from '../../pipes/rating-status-pipe';
import { ShortDescriptionPipe } from '../../pipes/short-description-pipe';

@Component({
  selector: 'app-show-details',
  standalone: true,
  imports: [
    CommonModule,
    RouterLink,
    RuntimeFormatPipe,
    GenreFormatPipe,
    ShowStatusPipe,
    RatingStatusPipe,
    ShortDescriptionPipe
  ],
  templateUrl: './show-details.html',
  styleUrl: './show-details.css'
})
export class ShowDetails implements OnInit {

  show: Show | null = null;
  loading = true;
  errorMessage = '';

  constructor(
    private route: ActivatedRoute,
    private showService: ShowService
  ) {}

  ngOnInit(): void {
    this.route.paramMap.subscribe(params => {
      const id = Number(params.get('id'));

      if (id) {
        this.loadShow(id);
      } else {
        this.errorMessage = 'Invalid show ID.';
        this.loading = false;
      }
    });
  }

  loadShow(id: number): void {
    this.loading = true;
    this.errorMessage = '';
    this.show = null;

    this.showService.getShowById(id).subscribe({
      next: (data) => {
        this.show = data;
        this.loading = false;
      },
      error: () => {
        this.errorMessage = 'Unable to load show details. Please try again.';
        this.loading = false;
      }
    });
  }

  retryLoadShow(): void {
    const id = Number(this.route.snapshot.paramMap.get('id'));

    if (id) {
      this.loadShow(id);
    }
  }
}
