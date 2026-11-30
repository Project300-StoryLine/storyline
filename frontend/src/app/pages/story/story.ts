import { Component, computed, inject } from '@angular/core';
import { toSignal } from '@angular/core/rxjs-interop';
import { DatePipe } from '@angular/common';
import { ActivatedRoute, RouterLink } from '@angular/router';
import { startWith, switchMap } from 'rxjs';
import { StoryService, storySources } from '../../services/story';
import { StripHtmlPipe } from '../../pipes/strip-html';
import { ArticleImage } from '../../components/article-image/article-image';

// One event covered by several outlets, shown as a timeline of how the coverage developed
@Component({
  selector: 'app-story',
  imports: [RouterLink, DatePipe, StripHtmlPipe, ArticleImage],
  templateUrl: './story.html',
})
export class StoryPage {
  private route = inject(ActivatedRoute);
  private storyService = inject(StoryService);

  // null while loading, undefined if the story doesn't exist
  story = toSignal(
    this.route.paramMap.pipe(
      switchMap(params => this.storyService.getById(params.get('id')!).pipe(startWith(null)))
    ),
    { initialValue: null }
  );

  // Oldest first, so the page reads as the story unfolding
  timeline = computed(() =>
    [...(this.story()?.articles ?? [])].sort((a, b) => a.pubDate.localeCompare(b.pubDate))
  );

  sources = computed(() => (this.story() ? storySources(this.story()!) : []));
  firstReported = computed(() => this.timeline()[0]?.pubDate);
  lastUpdated = computed(() => this.timeline().at(-1)?.pubDate);
}
