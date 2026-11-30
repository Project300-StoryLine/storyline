import { Component, input } from '@angular/core';
import { DatePipe } from '@angular/common';
import { RouterLink } from '@angular/router';
import { Article } from '../../models/article';
import { ArticleImage } from '../article-image/article-image';

@Component({
  selector: 'app-article-card',
  imports: [RouterLink, DatePipe, ArticleImage],
  templateUrl: './article-card.html',
})

export class ArticleCard {
  article = input.required<Article>();
}