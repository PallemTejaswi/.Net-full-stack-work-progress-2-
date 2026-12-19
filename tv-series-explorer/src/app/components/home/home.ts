
import { Component, OnInit, inject } from '@angular/core';
import { CommonModule } from '@angular/common';
import { RouterLink } from '@angular/router';

import { ShowService } from '../../services/show';
import { Show } from '../../models/show';
import { ShowCard } from '../show-card/show-card';

@Component({
  selector: 'app-home',
  standalone: true,
  imports: [CommonModule, RouterLink, ShowCard],
  templateUrl: './home.html',
  styleUrl: './home.css'
})
export class Home implements OnInit {

  private showService = inject(ShowService);

  featuredShows: Show[] = [];
  trendingShows: Show[] = [];

  loading = false;
  errorMessage = '';

  ngOnInit(): void {
    this.loadShows();
  }

  loadShows(): void {
    this.loading = true;
    this.errorMessage = '';

    this.showService.getAllShows().subscribe({
      next: (data: Show[]) => {
        const availableShows = (data || []).filter(
          show => show.image?.original || show.image?.medium
        );

        this.featuredShows = [...availableShows]
          .sort(
            (a, b) =>
              (b.rating?.average ?? 0) -
              (a.rating?.average ?? 0)
          )
          .slice(0, 8);

        this.trendingShows = [...availableShows]
          .filter(show => (show.rating?.average ?? 0) >= 7)
          .slice(8, 16);

        this.loading = false;
      },

      error: () => {
        this.errorMessage =
          'Unable to load TV shows. Please check your internet connection.';
        this.loading = false;
      }
    });
  }
}
