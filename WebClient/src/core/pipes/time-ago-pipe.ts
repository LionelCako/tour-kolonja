import { Pipe, PipeTransform, inject } from '@angular/core';
import { CustomTranslateService } from '../services/translate-service';
import { Observable, of, catchError, shareReplay } from 'rxjs';

@Pipe({
  name: 'timeAgo',
  pure: false
})
export class TimeAgoPipe implements PipeTransform {

  private translateService = inject(CustomTranslateService);
  private cache = new Map<string, Observable<string>>();

  transform(value: string): Observable<string> {
    if (!value) return of('');

    let targetLang = localStorage.getItem('lang');
    if(!targetLang){
      targetLang = 'en'
    }

    // Compute the base English string first
    const seconds = Math.floor((+new Date() - +new Date(value)) / 1000);
    let baseText = '';

    if (seconds < 29) {
      baseText = 'Just now';
    } else {
      const intervals: { [key: string]: number } = {
        'year': 31536000,
        'month': 2592000,
        'week': 604800,
        'day': 86400,
        'hour': 3600,
        'minute': 60,
        'second': 1
      };
      for (const i in intervals) {
        const counter = Math.floor(seconds / intervals[i]);
        if (counter > 0) {
          const unit = counter === 1 ? i : i + 's';
          baseText = `${counter} ${unit} ago`;
          break;
        }
      }
    }

    const key = `${targetLang}-${baseText}`;
    if (!this.cache.has(key)) {
      const translation$ = this.translateService.translate(baseText, targetLang, 'en').pipe(
        catchError(() => of(baseText)),
        shareReplay(1)
      );
      this.cache.set(key, translation$);
    }

    return this.cache.get(key)!;
  }
}
