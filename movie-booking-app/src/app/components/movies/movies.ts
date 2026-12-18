
import { Component } from '@angular/core';
import { CommonModule } from '@angular/common';
import { FormsModule } from '@angular/forms';

import { Movie } from '../../models/movie';
import { MOVIES } from '../../data/movies-data';
import { MovieCard } from '../movie-card/movie-card';

interface Booking {
  movieId: number;
  movieName: string;
  ticketCount: number;
  totalPrice: number;
}

@Component({
  selector: 'app-movies',
  standalone: true,
  imports: [CommonModule, FormsModule, MovieCard],
  templateUrl: './movies.html',
  styleUrl: './movies.css'
})
export class Movies {

  movies: Movie[] = MOVIES;

  searchTerm: string = '';

  selectedLanguage: string = 'All Languages';
  selectedStatus: string = 'All Status';

  sortOption: string = 'default';

  bookings: Booking[] = this.loadBookings();

  languages: string[] = [
    'All Languages',
    'Telugu',
    'Tamil',
    'Hindi',
    'Malayalam',
    'English'
  ];

  statuses: string[] = [
    'All Status',
    'Now Showing',
    'Coming Soon',
    'Housefull'
  ];

  showTimings: string[] = [
    '10:00 AM',
    '01:00 PM',
    '04:00 PM',
    '07:00 PM',
    '10:00 PM'
  ];

  // Load Bookings
  loadBookings(): Booking[] {
    const savedBookings = localStorage.getItem('movieBookings');

    if (savedBookings) {
      try {
        return JSON.parse(savedBookings) as Booking[];
      } catch {
        return [];
      }
    }

    return [];
  }

  // Save Bookings
  saveBookings(): void {
    localStorage.setItem(
      'movieBookings',
      JSON.stringify(this.bookings)
    );
  }

  // Add Booking
  addBooking(booking: Booking): void {
    this.bookings.push(booking);
    this.saveBookings();
  }

  // Cancel Booking
  cancelBooking(index: number): void {

    const booking = this.bookings[index];

    if (!booking) {
      return;
    }

    const confirmCancel = confirm(
      'Are you sure you want to cancel ' +
      booking.movieName + ' booking?'
    );

    if (confirmCancel) {

      const movie = this.movies.find(
        m => m.id === booking.movieId
      );

      if (movie) {
        movie.availableSeats += booking.ticketCount;

        if (movie.status === 'Housefull') {
          movie.status = 'Now Showing';
        }
      }

      this.bookings.splice(index, 1);

      this.saveBookings();

      alert('Booking cancelled successfully!');
    }
  }

  // Clear Bookings
  clearBookings(): void {

    const confirmClear = confirm(
      'Are you sure you want to clear all bookings?'
    );

    if (confirmClear) {
      this.bookings = [];
      localStorage.removeItem('movieBookings');
      alert('All bookings cleared successfully!');
    }
  }

  // Total Bookings
  get totalBookings(): number {
    return this.bookings.length;
  }

  // Total Tickets Booked
  get totalTickets(): number {
    return this.bookings.reduce(
      (total, booking) => total + booking.ticketCount,
      0
    );
  }

  // Total Amount Collected
  get totalAmount(): number {
    return this.bookings.reduce(
      (total, booking) => total + booking.totalPrice,
      0
    );
  }

  // Filter Movies
  get filteredMovies(): Movie[] {

    return this.movies.filter(movie => {

      const searchMatch =
        movie.name.toLowerCase().includes(this.searchTerm.toLowerCase()) ||
        movie.language.toLowerCase().includes(this.searchTerm.toLowerCase()) ||
        movie.genre.toLowerCase().includes(this.searchTerm.toLowerCase());

      const languageMatch =
        this.selectedLanguage === 'All Languages' ||
        movie.language === this.selectedLanguage;

      const statusMatch =
        this.selectedStatus === 'All Status' ||
        movie.status === this.selectedStatus;

      return searchMatch && languageMatch && statusMatch;
    });
  }

  // Sort Movies
  get sortedMovies(): Movie[] {

    const result = [...this.filteredMovies];

    switch (this.sortOption) {

      case 'ratingHigh':
        return result.sort((a, b) => b.rating - a.rating);

      case 'ratingLow':
        return result.sort((a, b) => a.rating - b.rating);

      case 'priceLow':
        return result.sort((a, b) => a.ticketPrice - b.ticketPrice);

      case 'priceHigh':
        return result.sort((a, b) => b.ticketPrice - a.ticketPrice);

      default:
        return result;
    }
  }

  // Reset Filters
  resetFilters(): void {
    this.searchTerm = '';
    this.selectedLanguage = 'All Languages';
    this.selectedStatus = 'All Status';
    this.sortOption = 'default';
  }

}
