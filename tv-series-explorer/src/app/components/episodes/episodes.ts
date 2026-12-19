
import { Component, OnInit } from '@angular/core';
import { CommonModule } from '@angular/common';
import { ActivatedRoute, RouterLink } from '@angular/router';

import { ShowService } from '../../services/show';
import { Episode } from '../../models/episode';
import { RuntimeFormatPipe } from '../../pipes/runtime-format-pipe';
import { ShortDescriptionPipe } from '../../pipes/short-description-pipe';

interface SeasonGroup {
  season: number;
  episodes: Episode[];
}

@Component({
  selector: 'app-episodes',
  standalone: true,
  imports: [
    CommonModule,
    RouterLink,
    RuntimeFormatPipe,
    ShortDescriptionPipe
  ],
  templateUrl: './episodes.html',
  styleUrl: './episodes.css'
})
export class Episodes implements OnInit {

  showId = 0;
  showName = 'TV Series';
  episodes: Episode[] = [];
  seasonGroups: SeasonGroup[] = [];

  loading = true;
  errorMessage = '';

  constructor(
    private route: ActivatedRoute,
    private showService: ShowService
  ) {}

  ngOnInit(): void {
    this.route.paramMap.subscribe(params => {
      this.showId = Number(params.get('id'));

      if (this.showId) {
        this.loadShowName();
        this.loadEpisodes();
      } else {
        this.errorMessage = 'Invalid show ID.';
        this.loading = false;
      }
    });
  }

  loadShowName(): void {
    this.showService.getShowById(this.showId).subscribe({
      next: (show) => {
        this.showName = show.name;
      },
      error: () => {
        this.showName = 'TV Series';
      }
    });
  }

  loadEpisodes(): void {
    this.loading = true;
    this.errorMessage = '';

    this.showService.getEpisodesByShowId(this.showId).subscribe({
      next: (data) => {
        this.episodes = data || [];

        this.seasonGroups = [];

        const seasons = new Map<number, Episode[]>();

        this.episodes.forEach(episode => {
          if (!seasons.has(episode.season)) {
            seasons.set(episode.season, []);
          }

          seasons.get(episode.season)?.push(episode);
        });

        this.seasonGroups = Array.from(seasons.entries())
          .map(([season, episodes]) => ({
            season,
            episodes
          }))
          .sort((a, b) => a.season - b.season);

        this.loading = false;
      },
      error: () => {
        this.errorMessage = 'Unable to load episodes. Please try again.';
        this.loading = false;
      }
    });
  }

  retryLoadEpisodes(): void {
    this.loadEpisodes();
  }
}
