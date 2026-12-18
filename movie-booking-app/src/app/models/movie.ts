
export interface Movie {
  id: number;
  name: string;
  poster: string;
  language: string;
  genre: string;
  description: string;
  releaseDate: string;
  duration: number;
  ticketPrice: number;
  discount: number;
  rating: number;
  availableSeats: number;
  status: 'Now Showing' | 'Coming Soon' | 'Housefull';
}
