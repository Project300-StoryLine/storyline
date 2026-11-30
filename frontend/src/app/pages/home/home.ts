import { Component, computed, inject, signal } from '@angular/core';
import { toSignal } from '@angular/core/rxjs-interop';
import { DatePipe } from '@angular/common';
import { RouterLink } from '@angular/router';
import { ArticleCard } from '../../components/article-card/article-card';
import { ArticleService } from '../../services/article';
import { StoryService, storyImage, storyLatestDate, storySources } from '../../services/story';
import { StoryCard } from '../../components/story-card/story-card';
import { TOPICS } from '../../constants/topics';
import { StripHtmlPipe } from '../../pipes/strip-html';
import { ArticleImage } from '../../components/article-image/article-image';
import { SkeletonCard } from '../../components/skeleton-card/skeleton-card';

@Component({
  selector: 'app-home',
  imports: [ArticleCard, StoryCard, RouterLink, DatePipe, StripHtmlPipe, ArticleImage, SkeletonCard],
  templateUrl: './home.html',
})
export class Home {
  private articleService = inject(ArticleService);
  private storyService = inject(StoryService);

  // undefined until the API answers, which is how the page knows it's still loading
  articles = toSignal(this.articleService.getLatest());
  stories = toSignal(this.storyService.getAll());
  articlesLoading = computed(() => this.articles() === undefined);
  storiesLoading = computed(() => this.stories() === undefined);

  today = new Date();
  topics = TOPICS;
  selectedTopic = signal('All');

  // Stories covered by 2+ articles (so there's coverage to compare).
  // Biggest stories first; if two have the same number of articles, the most recently updated wins.
  developingStories = computed(() =>
    (this.stories() ?? [])
      .filter(story => story.articles.length >= 2)
      .sort((a, b) =>
        b.articles.length - a.articles.length ||
        storyLatestDate(b).localeCompare(storyLatestDate(a))
      )
  );

  // The top of the page: the biggest current story if there is one...
  topCluster = computed(() => this.developingStories()[0]);
  topClusterImage = computed(() => (this.topCluster() ? storyImage(this.topCluster()!) : undefined));
  topClusterSources = computed(() => (this.topCluster() ? storySources(this.topCluster()!) : []));
  moreStories = computed(() => this.developingStories().slice(1, 4));

  // ...otherwise fall back to the newest article, as before
  // (waits for stories, so the grid doesn't shift when the top box is decided)
  topArticle = computed(() =>
    this.storiesLoading() || this.topCluster() ? undefined : (this.articles() ?? [])[0]
  );

  // The grid skips the newest article only when it's already shown at the top
  latest = computed(() => {
    const all = this.articles() ?? [];
    const rest = this.topArticle() ? all.slice(1) : all;
    const topic = this.selectedTopic();
    return topic === 'All' ? rest : rest.filter(a => a.category === topic);
  });

  // Placeholder until the entities API exists
  mostMentioned = [
    { name: 'Aoife Brennan', kind: 'Person', initials: 'AB' },
    { name: 'Ciarán Doyle', kind: 'Person', initials: 'CD' },
    { name: 'HSE', kind: 'Organisation', initials: 'HSE' },
    { name: 'Dáil Éireann', kind: 'Organisation', initials: 'DÉ' },
  ];
}