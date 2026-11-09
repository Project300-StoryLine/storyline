import { Component } from '@angular/core';
import { RouterLink } from '@angular/router';

@Component({
  selector: 'app-article',
  imports: [RouterLink],
  templateUrl: './article.html',
  styleUrl: './article.css',
})
export class Article {
  people = [1, 2, 3];
  organisations = [1, 2];
  places = [1, 2];
  related = [1, 2, 3];
}
