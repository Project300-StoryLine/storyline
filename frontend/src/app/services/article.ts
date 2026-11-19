import { Injectable } from '@angular/core';
import { Observable, of } from 'rxjs';
import { Article } from '../models/article';

@Injectable({ providedIn: 'root' })

export class ArticleService {
  
  private articles: Article[] = [
    {
      id: '1',
      title: 'Government unveils plan to fast-track social housing delivery',
      content: 'New measures would shorten planning timelines for council-led schemes.',
      link: 'https://example.com',
      imageUrl: 'https://picsum.photos/seed/housing/800/450',
      pubDate: '2026-11-19T10:42:00Z',
      source: 'The Irish Times',
      category: 'Housing',
      storyId: 's1',
    },
    {
      id: '2',
      title: 'Nurses warn of winter pressure on emergency departments',
      content: 'Unions say staffing gaps will leave hospitals stretched as flu season begins.',
      link: 'https://example.com',
      imageUrl: 'https://picsum.photos/seed/health/800/450',
      pubDate: '2026-11-19T09:15:00Z',
      source: 'TheJournal.ie',
      category: 'Health',
    },
    {
      id: '3',
      title: 'Councils see rise in planning appeals for one-off rural homes',
      content: 'Figures show more decisions are being challenged.',
      link: 'https://example.com',
      pubDate: '2026-11-19T07:30:00Z',
      source: 'RTÉ News',
      category: 'Housing',
    },
  ];

  getLatest(): Observable<Article[]> {
    return of(this.articles);
  }

  getById(id: string): Observable<Article | undefined> {
    return of(this.articles.find(a => a.id === id));
  }
}