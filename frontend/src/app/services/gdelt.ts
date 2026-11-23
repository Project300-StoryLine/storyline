import { Injectable, inject } from '@angular/core';
import { HttpClient, HttpErrorResponse } from '@angular/common/http';
import { Observable } from 'rxjs';
import { environment } from '../../environments/environment';
import { GdeltSearchRequest, GdeltSearchResponse } from '../models/gdelt-result';

@Injectable({ providedIn: 'root' })
export class GdeltService {
  private http = inject(HttpClient);

  // Calls POST /api/gdelt-search on the StoryLine API
  search(request: GdeltSearchRequest): Observable<GdeltSearchResponse> {
    return this.http.post<GdeltSearchResponse>(`${environment.apiUrl}/api/gdelt-search`, request);
  }
}

// Below -1 negative, above +1 positive, in between neutral
export function toneLabel(tone: number): 'negative' | 'neutral' | 'positive' {
  if (tone <= -1) return 'negative';
  if (tone >= 1) return 'positive';
  return 'neutral';
}

// Turns an HTTP error into a message to show on the page.
// The backend sends 400 { error: "..." } with a message already written for users.
export function friendlyError(err: HttpErrorResponse): string {
  if (err.status === 400 && err.error?.error) return err.error.error;
  if (err.status === 0) return "Couldn't reach the StoryLine API. Is the backend running?";
  return 'Something went wrong with the archive search. Try again in a moment.';
}
