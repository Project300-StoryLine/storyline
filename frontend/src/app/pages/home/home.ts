import { Component } from '@angular/core';
import { ArticleCard } from '../../components/article-card/article-card';
import { RouterLink } from '@angular/router';

@Component({
  selector: 'app-home',
  imports: [ArticleCard, RouterLink],
  templateUrl: './home.html',
  styleUrl: './home.css',
})
export class Home {
  topics = ['All', 'Politics', 'Economy', 'Health', 'Housing', 'World', 'Climate'];
  articles = [1,2,3,4,5];
  people = [1,2,3,4,5];
  organisations = [1,2,3,4];
}
