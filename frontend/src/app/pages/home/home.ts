import { Component, computed, inject, signal } from '@angular/core';
import { toSignal } from '@angular/core/rxjs-interop';
import { DatePipe } from '@angular/common';
import { RouterLink } from '@angular/router';
import { ArticleCard } from '../../components/article-card/article-card';
import { ArticleService } from '../../services/article';

@Component({
  selector: 'app-home',
  imports: [ArticleCard, RouterLink, DatePipe],
  templateUrl: './home.html',
})
export class Home {

  private articleService = inject(ArticleService);
  
  articles = toSignal(this.articleService.getLatest(), { initialValue: [] });

  today = new Date();
  topics = ['All', 'Politics', 'Economy', 'Health', 'Housing', 'World', 'Climate'];
  selectedTopic = signal('All');

  // First article is the top story, the rest go in the grid
  topStory = computed(() => this.articles()[0]);
  latest = computed(() => {
    const rest = this.articles().slice(1);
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