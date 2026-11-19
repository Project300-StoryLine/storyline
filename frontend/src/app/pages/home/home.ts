import { Component, inject } from '@angular/core';
import { toSignal } from '@angular/core/rxjs-interop';
import { RouterLink } from '@angular/router';
import { ArticleCard } from '../../components/article-card/article-card';
import { ArticleService } from '../../services/article';

@Component({
  selector: 'app-home',
  imports: [ArticleCard, RouterLink],
  templateUrl: './home.html',
  styleUrl: './home.css',
})
export class Home {

  private articleService = inject(ArticleService);
  
  articles = toSignal(this.articleService.getLatest(), { initialValue: [] });

  topics = ['All', 'Politics', 'Economy', 'Health', 'Housing', 'World', 'Climate'];
  people = [1, 2, 3, 4, 5];
  organisations = [1, 2, 3, 4];
}