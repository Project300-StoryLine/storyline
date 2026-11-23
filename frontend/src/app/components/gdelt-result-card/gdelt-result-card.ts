import { Component, input } from '@angular/core';
import { DatePipe } from '@angular/common';
import { GdeltArticle } from '../../models/gdelt-result';
import { ToneBadge } from '../tone-badge/tone-badge';

// One GDELT archive result. Links straight out to the source, since these aren't in our database.
@Component({
  selector: 'app-gdelt-result-card',
  imports: [DatePipe, ToneBadge],
  templateUrl: './gdelt-result-card.html',
})
export class GdeltResultCard {
  article = input.required<GdeltArticle>();
}
