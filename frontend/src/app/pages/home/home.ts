import { Component } from '@angular/core';
import { ArticleCard } from '../../components/article-card/article-card';

@Component({
  selector: 'app-home',
  imports: [ArticleCard],
  templateUrl: './home.html',
  styleUrl: './home.css',
})
export class Home {}
