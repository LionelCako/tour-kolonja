import { HttpClient, HttpHeaders } from '@angular/common/http';
import { Injectable, inject } from '@angular/core';
import { Observable, map } from 'rxjs';
import { environment } from '../../environments/environment';

@Injectable({
  providedIn: 'root'
})
export class CustomTranslateService {
  private apiUrl = environment.libreTranslate;

  private http = inject(HttpClient);

  translate(text: string, target: string, source: string = 'en'): Observable<string> {
    const body = {
      q: text,
      source,
      target,
      format: 'text'
    };

    const headers = new HttpHeaders({ 'Content-Type': 'application/json' });

    return this.http.post<any>(this.apiUrl, body, { headers }).pipe(
      map(res => res?.translatedText ?? text)
    );
  }
}
