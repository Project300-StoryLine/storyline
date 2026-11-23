import { Component, computed, inject, signal } from '@angular/core';
import { toSignal } from '@angular/core/rxjs-interop';
import { ActivatedRoute, Router, RouterLink } from '@angular/router';
import { map, switchMap } from 'rxjs';
import { ArticleCard } from '../../components/article-card/article-card';
import { ArticleService } from '../../services/article';
import { TOPICS } from '../../constants/topics';

@Component({
  selector: 'app-search-results',
  imports: [ArticleCard, RouterLink],
  templateUrl: './search-results.html',
})
export class SearchResults {
  private route = inject(ActivatedRoute);
  private router = inject(Router);
  private articleService = inject(ArticleService);

  // The search term from the URL, e.g. /search?q=housing gives "housing"
  query = toSignal(this.route.queryParamMap.pipe(map(params => params.get('q') ?? '')), { initialValue: '' });

  // Re-run the search whenever the term in the URL changes
  results = toSignal(
    this.route.queryParamMap.pipe(switchMap(params => this.articleService.search(params.get('q') ?? ''))),
    { initialValue: [] }
  );

  topics = TOPICS;
  selectedTopic = signal('All');

  shown = computed(() => {
    const topic = this.selectedTopic();
    return topic === 'All' ? this.results() : this.results().filter(a => a.category === topic);
  });

  search(term: string) {
    this.selectedTopic.set('All');
    this.router.navigate(['/search'], { queryParams: { q: term.trim() } });
  }
}
