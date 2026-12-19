
import { Component, OnInit, inject } from '@angular/core';
import { CommonModule } from '@angular/common';
import { FormsModule } from '@angular/forms';

import { ShowService } from '../../services/show';
import { Show } from '../../models/show';
import { ShowCard } from '../show-card/show-card';

@Component({
  selector: 'app-shows',
  standalone: true,
  imports: [
    CommonModule,
    FormsModule,
    ShowCard
  ],
  templateUrl: './shows.html',
  styleUrl: './shows.css'
})
export class Shows implements OnInit {

  private showService = inject(ShowService);

  shows: Show[] = [];
  filteredShows: Show[] = [];

  searchText = '';

  selectedLanguage = 'All';
  selectedGenre = 'All';
  selectedRating = 'All';
  selectedStatus = 'All';

  languages: string[] = [];
  genres: string[] = [];
  statuses: string[] = [];

  loading = false;
  errorMessage = '';

  ngOnInit(): void {
    this.loadShows();
  }

  // Load TV shows from API
  loadShows(): void {

    this.loading = true;
    this.errorMessage = '';

    this.showService.getAllShows().subscribe({

      next: (data: Show[]) => {

        this.shows = data || [];

        this.languages = [
          ...new Set(
            this.shows
              .map(show => show.language)
              .filter((language): language is string => !!language)
          )
        ].sort();

        this.genres = [
          ...new Set(
            this.shows.flatMap(show => show.genres || [])
          )
        ].sort();

        this.statuses = [
          ...new Set(
            this.shows
              .map(show => show.status)
              .filter((status): status is string => !!status)
          )
        ].sort();

        this.applyFilters();

        this.loading = false;
      },

      error: () => {

        this.errorMessage =
          'Unable to connect to TVmaze. Please check your internet connection and try again.';

        this.loading = false;

      }

    });

  }

  // Search shows
  searchShows(): void {

    const value = this.searchText.trim();

    if (!value) {
      this.loadShows();
      return;
    }

    this.loading = true;
    this.errorMessage = '';

    this.showService.searchShows(value).subscribe({

      next: (data: Show[]) => {

        this.shows = data || [];

        this.applyFilters();

        this.loading = false;

      },

      error: () => {

        this.errorMessage =
          'Search could not be completed. Please try again.';

        this.loading = false;

      }

    });

  }

  // Apply filters
  applyFilters(): void {

    this.filteredShows = this.shows.filter(show => {

      const languageMatch =
        this.selectedLanguage === 'All' ||
        show.language === this.selectedLanguage;

      const genreMatch =
        this.selectedGenre === 'All' ||
        (show.genres || []).includes(this.selectedGenre);

      const rating = show.rating?.average;

      let ratingMatch = true;

      if (this.selectedRating === '8+') {

        ratingMatch = rating !== null &&
          rating !== undefined &&
          rating >= 8;

      } else if (this.selectedRating === '6+') {

        ratingMatch = rating !== null &&
          rating !== undefined &&
          rating >= 6;

      } else if (this.selectedRating === 'Below 6') {

        ratingMatch = rating !== null &&
          rating !== undefined &&
          rating < 6;

      } else if (this.selectedRating === 'Not Rated') {

        ratingMatch = rating === null ||
          rating === undefined;

      }

      const statusMatch =
        this.selectedStatus === 'All' ||
        show.status === this.selectedStatus;

      return languageMatch &&
        genreMatch &&
        ratingMatch &&
        statusMatch;

    });

  }

  // Reset all filters
  resetFilters(): void {

    this.searchText = '';
    this.selectedLanguage = 'All';
    this.selectedGenre = 'All';
    this.selectedRating = 'All';
    this.selectedStatus = 'All';

    this.loadShows();

  }

}
