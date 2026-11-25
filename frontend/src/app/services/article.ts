import { Injectable, inject } from '@angular/core';
import { HttpClient } from '@angular/common/http';
import { Observable, catchError, of } from 'rxjs';
import { environment } from '../../environments/environment';
import { Article, ArticleIntelligence, RelatedArticle } from '../models/article';

const API = `${environment.apiUrl}/articles`;

export interface ArticleTheme {
  code: string;
  label: string;
}

@Injectable({ providedIn: 'root' })
export class ArticleService {
  private http = inject(HttpClient);

  // GET /articles -> articles for the Home page (backend returns up to 100)
  getLatest(): Observable<Article[]> {
    return this.http.get<Article[]>(API);
  }

  // GET /articles/{id} -> one article, or undefined if it doesn't exist
  getById(id: string): Observable<Article | undefined> {
    return this.http.get<Article>(`${API}/${id}`).pipe(
      catchError(() => of(undefined))
    );
  }

  // GET /articles/{id}/themes -> human-readable GKG themes for an article
  getThemes(id: string): Observable<ArticleTheme[]> {
    return this.http.get<ArticleTheme[]>(`${API}/${id}/themes`).pipe(
      catchError(() => of([]))
    );
  }

  // GET /articles/{id}/intelligence -> parsed GDELT intelligence for an article
  getIntelligence(id: string): Observable<ArticleIntelligence> {
    return this.http.get<ArticleIntelligence>(`${API}/${id}/intelligence`).pipe(
      catchError(() => of({
        locations: [],
        people: [],
        organisations: [],
        tone: []
      }))
    );
  }

  // GET /articles/{id}/same-story -> other articles in the same Story
  // Not in the backend yet: until it is, this returns an empty list so the Article page still works
  getSameStory(id: string): Observable<Article[]> {
    return this.http.get<Article[]>(`${API}/${id}/same-story`).pipe(
      catchError(() => of([]))
    );
  }

  // GET /articles/{id}/related -> articles related through GDELT intelligence
  getRelated(id: string): Observable<RelatedArticle[]> {
    return this.http.get<RelatedArticle[]>(`${API}/${id}/related`).pipe(
      catchError(() => of([]))
    );
  }

  // GET /articles/search?q=housing -> articles whose title or summary match
  // Not in the backend yet: until it is, this returns no results instead of breaking the page
  search(query: string): Observable<Article[]> {
    if (!query.trim()) return of([]);
    return this.http.get<Article[]>(`${API}/search`, { params: { q: query.trim() } }).pipe(
      catchError(() => of([]))
    );
  }
}
