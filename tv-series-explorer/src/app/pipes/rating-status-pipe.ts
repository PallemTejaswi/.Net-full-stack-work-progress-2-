
import { Pipe, PipeTransform } from '@angular/core';

@Pipe({
  name: 'ratingStatus',
  standalone: true
})
export class RatingStatusPipe implements PipeTransform {

  transform(rating: number | null | undefined): string {
    if (rating === null || rating === undefined) {
      return 'Not Rated';
    }

    if (rating >= 9) return 'Outstanding';
    if (rating >= 8) return 'Excellent';
    if (rating >= 6) return 'Good';

    return 'Average';
  }
}
