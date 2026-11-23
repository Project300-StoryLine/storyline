import { Component, computed, inject, signal } from '@angular/core';
import { takeUntilDestroyed } from '@angular/core/rxjs-interop';
import { DatePipe, DecimalPipe } from '@angular/common';
import { ActivatedRoute, Params, RouterLink } from '@angular/router';
import { GdeltService, friendlyError, toneLabel } from '../../services/gdelt';
import { GdeltSearchRequest, GdeltSearchResponse } from '../../models/gdelt-result';
import { GDELT_MAX_RESULTS, domainsFor } from '../../constants/gdelt-options';
import { GdeltResultCard } from '../../components/gdelt-result-card/gdelt-result-card';

type ToneFilter = 'all' | 'negative' | 'neutral' | 'positive';

@Component({
  selector: 'app-advanced-results',
  imports: [RouterLink, DatePipe, DecimalPipe, GdeltResultCard],
  templateUrl: './advanced-results.html',
})
export class AdvancedResults {
  private route = inject(ActivatedRoute);
  private gdelt = inject(GdeltService);

  params = signal<Params>({});
  response = signal<GdeltSearchResponse | null>(null);
  loading = signal(true);
  errorMessage = signal<string | null>(null);

  // Filters the results we already have, in the browser, so it costs nothing on BigQuery
  toneFilter = signal<ToneFilter>('all');
  toneOptions: ToneFilter[] = ['all', 'negative', 'neutral', 'positive'];

  shown = computed(() => {
    const results = this.response()?.results ?? [];
    const tone = this.toneFilter();
    return tone === 'all' ? results : results.filter(r => toneLabel(r.tone) === tone);
  });

  hitLimit = computed(() => (this.response()?.count ?? 0) >= GDELT_MAX_RESULTS);
  gigabytesScanned = computed(() => (this.response()?.bytesProcessed ?? 0) / 1_000_000_000);

  // The search shown as chips at the top, e.g. "Person: Simon Harris"
  filterChips = computed(() => {
    const p = this.params();
    const chips: string[] = [];
    if (p['keywords']) chips.push(`Keywords: ${p['keywords']}`);
    if (p['person']) chips.push(`Person: ${p['person']}`);
    if (p['organisation']) chips.push(`Organisation: ${p['organisation']}`);
    if (p['topic']) chips.push(`Topic: ${p['topic']}`);
    if (p['sources']) chips.push(`Sources: ${p['sources'].split(',').join(', ')}`);
    return chips;
  });

  constructor() {
    // The search is kept in the URL, so it can be refreshed and shared.
    // Every time the URL changes (new search, or "Edit search" then search again), run it.
    this.route.queryParams.pipe(takeUntilDestroyed()).subscribe(params => {
      this.params.set(params);
      this.runSearch(params);
    });
  }

  private runSearch(params: Params) {
    this.loading.set(true);
    this.errorMessage.set(null);
    this.toneFilter.set('all');

    this.gdelt.search(toRequest(params)).subscribe({
      next: response => {
        this.response.set(response);
        this.loading.set(false);
      },
      error: err => {
        this.errorMessage.set(friendlyError(err));
        this.loading.set(false);
      },
    });
  }
}

// URL params -> the JSON body the API expects (GdeltSearchRequest.cs)
function toRequest(params: Params): GdeltSearchRequest {
  return {
    keywords: params['keywords'],
    person: params['person'],
    organisation: params['organisation'],
    topic: params['topic'],
    sources: params['sources'] ? domainsFor(params['sources'].split(',')) : [],
    fromDate: params['fromDate'],
    toDate: params['toDate'],
  };
}
