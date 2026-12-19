
import { Pipe, PipeTransform } from '@angular/core';

@Pipe({
  name: 'genreFormat',
  standalone: true
})
export class GenreFormatPipe implements PipeTransform {

  transform(genres: string[] | null | undefined): string {
    if (!genres || genres.length === 0) {
      return 'Not Available';
    }

    return genres.join(' | ');
  }
}
