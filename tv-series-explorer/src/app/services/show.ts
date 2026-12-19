
import { Injectable } from '@angular/core';
import { HttpClient } from '@angular/common/http';
import { Observable, map, timeout } from 'rxjs';

import { Show } from '../models/show';
import { Episode } from '../models/episode';
import { SearchResult } from '../models/search-result';

@Injectable({
  providedIn: 'root'
})
export class ShowService {

  private apiUrl = 'https://api.tvmaze.com';

  constructor(private http: HttpClient) {}

  // Get all TV shows
  getAllShows(): Observable<Show[]> {
    return this.http
      .get<Show[]>(`${this.apiUrl}/shows?page=0`)
      .pipe(timeout(30000));
  }

  // Get individual show details
  getShowById(id: number): Observable<Show> {
    return this.http
      .get<Show>(`${this.apiUrl}/shows/${id}`)
      .pipe(timeout(20000));
  }

  // Search TV shows
  searchShows(name: string): Observable<Show[]> {
    return this.http
      .get<SearchResult[]>(
        `${this.apiUrl}/search/shows?q=${encodeURIComponent(name)}`
      )
      .pipe(
        timeout(20000),
        map(results => results.map(item => item.show))
      );
  }

  // Get episodes of a show
  getEpisodesByShowId(id: number): Observable<Episode[]> {
    return this.http
      .get<Episode[]>(`${this.apiUrl}/shows/${id}/episodes`)
      .pipe(timeout(20000));
  }
}
