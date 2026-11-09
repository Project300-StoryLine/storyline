import { Component } from '@angular/core';
import { RouterLink } from '@angular/router';

@Component({
  selector: 'app-person',
  imports: [RouterLink],
  templateUrl: './person.html',
  styleUrl: './person.css',
})
export class Person {
  articles = [1, 2, 3, 4, 5];
  related = [1, 2, 3, 4, 5];
  sources = ['RTE', 'The Irish Times', 'TheJournal.ie', 'BBC News'];
}
