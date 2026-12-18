
import { Component, Input, Output, EventEmitter } from '@angular/core';
import { CommonModule } from '@angular/common';

import { Movie } from '../../models/movie';
import { MovieHighlight } from '../../directives/movie-highlight';
import { TrendingMovie } from '../../directives/trending-movie';
import { DiscountPricePipe } from '../../pipes/discount-price-pipe';

@Component({
  selector: 'app-movie-card',
  standalone: true,
  imports: [
    CommonModule,
    MovieHighlight,
    TrendingMovie,
    DiscountPricePipe
  ],
  templateUrl: './movie-card.html',
  styleUrl: './movie-card.css'
})
export class MovieCard {

  @Input() movie!: Movie;

  @Output() bookingConfirmed = new EventEmitter<{
    movieId: number;
    movieName: string;
    ticketCount: number;
    totalPrice: number;
  }>();

  bookTicket(): void {

    if (
      this.movie.status !== 'Now Showing' ||
      this.movie.availableSeats <= 0
    ) {
      alert('Tickets are not available!');
      return;
    }

    const tickets = prompt('Enter number of tickets:');

    if (tickets === null) {
      return;
    }

    const ticketCount = Number(tickets);

    if (!Number.isInteger(ticketCount) || ticketCount <= 0) {
      alert('Please enter a valid number of tickets!');
      return;
    }

    if (ticketCount > this.movie.availableSeats) {
      alert(
        'Only ' + this.movie.availableSeats +
        ' seats are available!'
      );
      return;
    }

    const finalPrice =
      this.movie.ticketPrice -
      (this.movie.ticketPrice * this.movie.discount / 100);

    const totalPrice = finalPrice * ticketCount;

    const confirmBooking = confirm(
      'Movie: ' + this.movie.name +
      '\nTickets: ' + ticketCount +
      '\nPrice per Ticket: ₹' + finalPrice.toFixed(2) +
      '\nTotal Amount: ₹' + totalPrice.toFixed(2) +
      '\n\nConfirm your booking?'
    );

    if (!confirmBooking) {
      return;
    }

    this.movie.availableSeats -= ticketCount;

    if (this.movie.availableSeats === 0) {
      this.movie.status = 'Housefull';
    }

    this.bookingConfirmed.emit({
      movieId: this.movie.id,
      movieName: this.movie.name,
      ticketCount: ticketCount,
      totalPrice: totalPrice
    });

    alert(
      'Booking Successful!' +
      '\nMovie: ' + this.movie.name +
      '\nTickets: ' + ticketCount +
      '\nTotal Amount: ₹' + totalPrice.toFixed(2) +
      '\nRemaining Seats: ' + this.movie.availableSeats
    );
  }
}
