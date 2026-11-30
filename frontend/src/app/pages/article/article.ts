import { Component, computed, inject } from '@angular/core';
import { toObservable, toSignal } from '@angular/core/rxjs-interop';
import { DatePipe } from '@angular/common';
import { ActivatedRoute, RouterLink } from '@angular/router';
import { of, startWith, switchMap } from 'rxjs';
import { ArticleService } from '../../services/article';
import { StoryService } from '../../services/story';
import { StripHtmlPipe } from '../../pipes/strip-html';
import { ArticleImage } from '../../components/article-image/article-image';
import { SkeletonCard } from '../../components/skeleton-card/skeleton-card';
import { ToneBadge } from '../../components/tone-badge/tone-badge';

@Component({
  selector: 'app-article',
  imports: [RouterLink, DatePipe, StripHtmlPipe, ArticleImage, SkeletonCard, ToneBadge],
  templateUrl: './article.html',
})
export class ArticlePage {
  private route = inject(ActivatedRoute);
  private articleService = inject(ArticleService);
  private storyService = inject(StoryService);

  // null while loading, undefined if the article doesn't exist.
  // startWith(null) shows the loading state again when moving from one article to another.
  article = toSignal(
    this.route.paramMap.pipe(
      switchMap(params => this.articleService.getById(params.get('id')!).pipe(startWith(null)))
    ),
    { initialValue: null }
  );

  // Retrieve human-readable GKG themes for the current article
  themes = toSignal(
    this.route.paramMap.pipe(
      switchMap(params => this.articleService.getThemes(params.get('id')!))
    ),
    { initialValue: [] }
  );

  // Retrieve parsed GDELT intelligence for the current article
  intelligence = toSignal(
    this.route.paramMap.pipe(
      switchMap(params => this.articleService.getIntelligence(params.get('id')!))
    ),
    {
      initialValue: {
        locations: [],
        people: [],
        organisations: [],
        tone: []
      }
    }
  );

  // GDELT's overall tone score for the article (the first of its tone metrics), or undefined if it has none
  averageTone = computed(() =>
    this.intelligence().tone.find(metric => metric.label === 'Average tone')?.value
  );

  // The story this article belongs to, loaded once the article (and its storyId) is in
  story = toSignal(
    toObservable(this.article).pipe(
      switchMap(article => (article?.storyId ? this.storyService.getById(article.storyId) : of(undefined)))
    )
  );

  // The other outlets' articles in the same story
  sameStory = computed(() =>
    (this.story()?.articles ?? []).filter(other => other.id !== this.article()?.id)
  );

  // Related articles based on GDELT intelligence. These take a few seconds to work out on the backend,
  // so the page shows a loading section while related() is still undefined.
  related = toSignal(
    this.route.paramMap.pipe(
      switchMap(params => this.articleService.getRelated(params.get('id')!).pipe(startWith(undefined)))
    )
  );
  relatedLoading = computed(() => this.related() === undefined);
  relatedArticles = computed(() => this.related() ?? []);
}
