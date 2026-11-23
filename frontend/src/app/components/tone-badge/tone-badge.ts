import { Component, computed, input } from '@angular/core';
import { toneLabel } from '../../services/gdelt';

// Small pill showing whether an article's tone is negative, neutral or positive
@Component({
  selector: 'app-tone-badge',
  template: `
    <span class="rounded-full px-2.5 py-0.5 text-xs font-semibold capitalize" [class]="classes()">
      {{ label() }}
    </span>
  `,
})
export class ToneBadge {
  tone = input.required<number>();

  label = computed(() => toneLabel(this.tone()));

  classes = computed(() => {
    switch (this.label()) {
      case 'negative': return 'bg-orange-100 text-orange-800 dark:bg-orange-950 dark:text-orange-300';
      case 'positive': return 'bg-sky-100 text-sky-800 dark:bg-sky-950 dark:text-sky-300';
      default:         return 'bg-slate-100 text-slate-700 dark:bg-slate-800 dark:text-slate-300';
    }
  });
}
