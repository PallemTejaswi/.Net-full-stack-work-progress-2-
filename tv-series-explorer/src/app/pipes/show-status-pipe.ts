
import { Pipe, PipeTransform } from '@angular/core';

@Pipe({
  name: 'showStatus',
  standalone: true
})
export class ShowStatusPipe implements PipeTransform {

  transform(status: string | null | undefined): string {
    if (!status) {
      return 'Unknown';
    }

    switch (status.toLowerCase()) {
      case 'running':
        return 'Currently Airing';

      case 'ended':
        return 'Series Completed';

      case 'to be determined':
        return 'Status Pending';

      case 'in development':
        return 'Under Development';

      default:
        return status;
    }
  }
}
