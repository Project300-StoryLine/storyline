import { Component, inject, signal } from '@angular/core';
import { FormBuilder, ReactiveFormsModule, Validators } from '@angular/forms';
import { ActivatedRoute, Router } from '@angular/router';
import { GDELT_MAX_DAYS, GDELT_SOURCES, GDELT_START_DATE, GDELT_TOPICS } from '../../constants/gdelt-options';

@Component({
  selector: 'app-advanced-search',
  imports: [ReactiveFormsModule],
  templateUrl: './advanced-search.html',
})
export class AdvancedSearch {
  private fb = inject(FormBuilder);
  private router = inject(Router);
  private route = inject(ActivatedRoute);

  topics = GDELT_TOPICS;
  sources = GDELT_SOURCES;
  maxDays = GDELT_MAX_DAYS;
  minDate = GDELT_START_DATE;
  today = daysAgo(0);

  // Names of the ticked sources, e.g. ['RTÉ', 'BBC']
  selectedSources = signal<string[]>([]);

  form = this.fb.nonNullable.group({
    keywords: '',
    person: '',
    organisation: '',
    topic: '',
    fromDate: [daysAgo(2), Validators.required],
    toDate: [daysAgo(0), Validators.required],
  });

  constructor() {
    // Refill the form from the URL: "Edit search" on the results page sends the old search back,
    // and "Try advanced search" on the Search page sends the keywords
    const params = this.route.snapshot.queryParams;
    if (Object.keys(params).length) {
      this.form.patchValue(params);
      this.selectedSources.set(params['sources'] ? params['sources'].split(',') : []);
    }
  }

  toggleSource(label: string) {
    this.selectedSources.update(list =>
      list.includes(label) ? list.filter(s => s !== label) : [...list, label]
    );
  }

  // Same date rules as the backend (BigQuerySearchService.Validate), so the user sees problems straight away.
  // The backend still checks again.
  get dateError(): string | null {
    const { fromDate, toDate } = this.form.getRawValue();
    if (!fromDate || !toDate) return 'Pick a from date and a to date.';
    if (toDate < fromDate) return "The to date can't be before the from date.";
    if (fromDate < GDELT_START_DATE) return "Searches can't go back before 19 February 2015.";
    if (toDate > this.today) return "The to date can't be in the future.";
    if (dayCount(fromDate, toDate) > GDELT_MAX_DAYS) return `Searches can cover at most ${GDELT_MAX_DAYS} days.`;
    return null;
  }

  search() {
    this.form.markAllAsTouched();
    if (this.dateError) return;

    const { keywords, person, organisation, topic, fromDate, toDate } = this.form.getRawValue();

    // Only put filled-in fields in the URL, e.g. /search/advanced?person=Simon%20Harris&fromDate=...
    const params: Record<string, string> = { fromDate, toDate };
    if (keywords.trim()) params['keywords'] = keywords.trim();
    if (person.trim()) params['person'] = person.trim();
    if (organisation.trim()) params['organisation'] = organisation.trim();
    if (topic) params['topic'] = topic;
    if (this.selectedSources().length) params['sources'] = this.selectedSources().join(',');

    this.router.navigate(['/search/advanced'], { queryParams: params });
  }

  clear() {
    this.form.reset();
    this.selectedSources.set([]);
  }
}

// A date as yyyy-mm-dd, the format <input type="date"> uses
function daysAgo(days: number): string {
  const date = new Date();
  date.setDate(date.getDate() - days);
  return date.toISOString().slice(0, 10);
}

// Counts both ends, so the 10th to the 16th is 7 days (same as the backend)
function dayCount(from: string, to: string): number {
  const msPerDay = 24 * 60 * 60 * 1000;
  return (Date.parse(to) - Date.parse(from)) / msPerDay + 1;
}
