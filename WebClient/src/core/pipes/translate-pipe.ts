import { inject, Pipe, PipeTransform } from '@angular/core';
import { Observable, of } from 'rxjs';
import { catchError, shareReplay } from 'rxjs/operators';
import { CustomTranslateService } from '../services/translate-service';

@Pipe({
  name: 'customTranslate',
  pure: false
})
export class CustomTranslatePipe implements PipeTransform {
  private cache = new Map<string, Observable<string>>();
  private translationService = inject(CustomTranslateService);

  transform(value: string, targetLang: string, sourceLang: string = 'en'): Observable<string> {
    if (!value) return of('');
    
    const key = `${sourceLang}-${targetLang}-${value}`;
    if (!this.cache.has(key)) {
      const translation$ = this.translationService.translate(value, targetLang, sourceLang).pipe(
        catchError(() => of(value)), // fallback to original
        shareReplay(1) // cache result
      );
      this.cache.set(key, translation$);
    }
    return this.cache.get(key)!;
  }


}
