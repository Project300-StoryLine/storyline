import { Component } from '@angular/core';

// A grey, pulsing card the same shape as ArticleCard, shown while articles are loading
@Component({
  selector: 'app-skeleton-card',
  template: `
    <div class="flex h-full animate-pulse flex-col overflow-hidden rounded-2xl border border-slate-200 bg-white dark:border-slate-800 dark:bg-slate-900" aria-hidden="true">
      <div class="aspect-video w-full bg-slate-200 dark:bg-slate-800"></div>
      <div class="flex flex-col gap-3 p-4">
        <div class="h-4 w-1/3 rounded bg-slate-200 dark:bg-slate-800"></div>
        <div class="h-5 w-full rounded bg-slate-200 dark:bg-slate-800"></div>
        <div class="h-5 w-2/3 rounded bg-slate-200 dark:bg-slate-800"></div>
      </div>
    </div>
  `,
})
export class SkeletonCard {}
