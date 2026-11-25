import { Component, inject } from '@angular/core';
import { toSignal } from '@angular/core/rxjs-interop';
import { DatePipe } from '@angular/common';
import { ActivatedRoute, RouterLink } from '@angular/router';
import { switchMap } from 'rxjs';
import { ArticleService } from '../../services/article';

@Component({
  selector: 'app-article',
  imports: [RouterLink, DatePipe],
  templateUrl: './article.html',
})
export class ArticlePage {

  private route = inject(ActivatedRoute);

  private articleService = inject(ArticleService);

  article = toSignal(
    this.route.paramMap.pipe(
      switchMap(params => this.articleService.getById(params.get('id')!))
    )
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

  sameStory = toSignal(
    this.route.paramMap.pipe(
      switchMap(params => this.articleService.getSameStory(params.get('id')!))
    ),
    { initialValue: [] }
  );

  // Retrieve related articles based on GDELT intelligence
  related = toSignal(
    this.route.paramMap.pipe(
      switchMap(params => this.articleService.getRelated(params.get('id')!))
    ),
    { initialValue: [] }
  );
}
