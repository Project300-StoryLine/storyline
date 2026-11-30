import { Injectable, inject } from '@angular/core';
import { HttpClient } from '@angular/common/http';
import { Observable, catchError, of, shareReplay } from 'rxjs';
import { environment } from '../../environments/environment';
import { Story } from '../models/story';

const API = `${environment.apiUrl}/stories`;

@Injectable({ providedIn: 'root' })
export class StoryService {
  private http = inject(HttpClient);

  // GET /stories -> stories with their articles.
  // Cached like ArticleService.getLatest(). Only a successful answer is kept, so a failed request is tried again next time.
  private all$ = this.http.get<Story[]>(API).pipe(shareReplay(1));

  getAll(): Observable<Story[]> {
    return this.all$.pipe(
      catchError(() => of([])) // if it fails, Home falls back to the top article
    );
  }

  // GET /stories/{id} -> one story with its articles, or undefined if it doesn't exist
  getById(id: string): Observable<Story | undefined> {
    return this.http.get<Story>(`${API}/${id}`).pipe(
      catchError(() => of(undefined))
    );
  }
}

// The Story table only stores a title, so everything else is worked out from its articles.

// Each outlet once, e.g. ['RTÉ News', 'The Irish Times']
export function storySources(story: Story): string[] {
  return [...new Set(story.articles.map(a => a.source))];
}

// The first picture any of its articles has
export function storyImage(story: Story): string | undefined {
  const withImage = story.articles.find(a => a.sharingImage || a.imageUrl);
  return withImage?.sharingImage || withImage?.imageUrl || undefined;
}

// When the newest article in the story was published
export function storyLatestDate(story: Story): string {
  return story.articles.map(a => a.pubDate).sort().at(-1) ?? '';
}
