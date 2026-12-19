
import { Pipe, PipeTransform } from '@angular/core';

@Pipe({
  name: 'shortDescription',
  standalone: true
})
export class ShortDescriptionPipe implements PipeTransform {

  transform(
    description: string | null | undefined,
    limit: number = 120
  ): string {
    if (!description) {
      return 'No description available.';
    }

    const cleanText = description.replace(/<[^>]*>/g, '').trim();

    if (cleanText.length <= limit) {
      return cleanText;
    }

    return cleanText.substring(0, limit) + '...';
  }
}
