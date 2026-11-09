import { Component } from '@angular/core';
import { RouterLink } from '@angular/router';

@Component({
  selector: 'app-search-results',
  imports: [RouterLink],
  templateUrl: './search-results.html',
  styleUrl: './search-results.css',
})
export class SearchResults {
  sources = ['RTÉ', 'The Irish Times', 'TheJournal.ie', 'BBC News'];
  topics = ['All topics', 'Politics', 'Economy', 'Health', 'Housing', 'World', 'Climate'];
  countries = ['All countries', 'Ireland', 'United Kingdom', 'United States'];
  results = [1, 2, 3, 4, 5, 6, 7];
  pages = [1, 2, 3];
}
