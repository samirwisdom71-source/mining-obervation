import { Pipe, PipeTransform } from '@angular/core';



@Pipe({
  standalone: true,
  name: 'substring'
})
export class SubstringPipe implements PipeTransform {

  transform(value: string, start: number, end?: number): string {
    if (!value) {
      return '';
    }

    if (end && value.length > end) {
      return value.substring(start, end) + '...';
    }

    return value.substring(start, end);
  }
}
