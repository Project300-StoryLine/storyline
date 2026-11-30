import { Component, computed, inject, signal } from '@angular/core';
import { toSignal } from '@angular/core/rxjs-interop';
import { ActivatedRoute, Router, RouterLink } from '@angular/router';
import { map, startWith, switchMap } from 'rxjs';
import { ArticleCard } from '../../components/article-card/article-card';
import { ArticleService } from '../../services/article';
import { TOPICS } from '../../constants/topics';
import { SkeletonCard } from '../../components/skeleton-card/skeleton-card';

@Component({
  selector: 'app-search-results',
  imports: [ArticleCard, RouterLink, SkeletonCard],
  templateUrl: './search-results.html',
})
export class SearchResults {
  private route = inject(ActivatedRoute);
  private router = inject(Router);
  private articleService = inject(ArticleService);

  // The search term from the URL, e.g. /search?q=housing gives "housing"
  query = toSignal(this.route.queryParamMap.pipe(map(params => params.get('q') ?? '')), { initialValue: '' });

  // Re-run the search whenever the term in the URL changes.
  // startWith(undefined) clears the old results while the new search loads.
  results = toSignal(
    this.route.queryParamMap.pipe(
      switchMap(params => this.articleService.search(params.get('q') ?? '').pipe(startWith(undefined)))
    )
  );
  loading = computed(() => this.results() === undefined);

  topics = TOPICS;
  selectedTopic = signal('All');

  shown = computed(() => {
    const topic = this.selectedTopic();
    const results = this.results() ?? [];
    return topic === 'All' ? results : results.filter(a => a.category === topic);
  });

  search(term: string) {
    this.selectedTopic.set('All');
    this.router.navigate(['/search'], { queryParams: { q: term.trim() } });
  }
}
