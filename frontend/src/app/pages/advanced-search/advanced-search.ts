import { Component } from '@angular/core';
import { RouterLink } from '@angular/router';

@Component({
  selector: 'app-advanced-search',
  imports: [RouterLink],
  templateUrl: './advanced-search.html',
  styleUrl: './advanced-search.css',
})
export class AdvancedSearch {
  sources = ['RTE', 'The Irish Times', 'TheJournal.ie', 'BBC News'];
  topics = ['All Topics', 'Politics', 'Economy', 'Health', 'Housing', 'World', 'Climate'];
  countries = ['All countries', 'Ireland', 'United Kingdom', 'United States'];
}
