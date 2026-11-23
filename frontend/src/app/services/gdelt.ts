import { Injectable, inject } from '@angular/core';
import { HttpClient, HttpErrorResponse } from '@angular/common/http';
import { Observable, delay, of } from 'rxjs';
import { environment } from '../../environments/environment';
import { GdeltArticle, GdeltSearchRequest, GdeltSearchResponse } from '../models/gdelt-result';

@Injectable({ providedIn: 'root' })
export class GdeltService {
  private http = inject(HttpClient);

  // Calls POST /api/gdelt-search on the StoryLine API
  search(request: GdeltSearchRequest): Observable<GdeltSearchResponse> {
    if (environment.useFakeData) {
      return this.fakeSearch(request);
    }
    return this.http.post<GdeltSearchResponse>(`${environment.apiUrl}/api/gdelt-search`, request);
  }

  // ---------- Fake data, used while environment.useFakeData is true ----------

  private fake: GdeltArticle[] = [
    {
      title: 'Housing plan aims to speed up delivery of council homes',
      url: 'https://www.rte.ie/news/',
      imageUrl: 'https://picsum.photos/seed/gdelt1/640/360',
      sourceName: 'rte.ie',
      publishedAt: '2026-11-19T10:00:00Z',
      people: ['Ciaran Doyle', 'Aoife Brennan'],
      organisations: ['Department Of Housing', 'Dail Eireann'],
      tone: -1.8,
    },
    {
      title: 'Planning reforms face scrutiny at Oireachtas committee',
      url: 'https://www.irishtimes.com/',
      imageUrl: 'https://picsum.photos/seed/gdelt2/640/360',
      sourceName: 'irishtimes.com',
      publishedAt: '2026-11-18T15:30:00Z',
      people: ['Aoife Brennan'],
      organisations: ['Oireachtas'],
      tone: -3.4,
    },
    {
      title: 'www.thejournal.ie/hse-winter-plan-6543210-nov2026',
      url: 'https://www.thejournal.ie/',
      imageUrl: null,
      sourceName: 'thejournal.ie',
      publishedAt: '2026-11-17T08:10:00Z',
      people: [],
      organisations: ['Health Service Executive'],
      tone: 0.4,
    },
    {
      title: 'Offshore wind projects off west coast get green light',
      url: 'https://www.irishexaminer.com/',
      imageUrl: 'https://picsum.photos/seed/gdelt4/640/360',
      sourceName: 'irishexaminer.com',
      publishedAt: '2026-11-16T12:45:00Z',
      people: [],
      organisations: ['ESB'],
      tone: 2.6,
    },
  ];

  private fakeSearch(r: GdeltSearchRequest): Observable<GdeltSearchResponse> {
    const contains = (text: string, term?: string) =>
      !term || text.toLowerCase().includes(term.toLowerCase());

    const results = this.fake.filter(a =>
      contains(a.title, r.keywords) &&
      contains(a.people.join(' '), r.person) &&
      contains(a.organisations.join(' '), r.organisation) &&
      (r.sources.length === 0 || r.sources.includes(a.sourceName))
    );

    return of({ results, count: results.length, bytesProcessed: 1_250_000_000 }).pipe(delay(1500));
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
