import { Component, computed, input, signal } from '@angular/core';

// An article's picture, or the StoryLine placeholder if it has none or the picture fails to load.
// Size it from outside, e.g. <app-article-image [src]="url" class="aspect-video w-full" />
@Component({
  selector: 'app-article-image',
  host: { class: 'flex items-center justify-center overflow-hidden bg-slate-200 dark:bg-slate-800' },
  template: `
    @if (showPhoto()) {
      <img [src]="src()" alt="" loading="lazy" (error)="failedSrc.set(src())" class="size-full object-cover" />
    } @else {
      <img src="placeholder.svg" alt="" class="w-1/5 max-w-16 opacity-80" />
    }
  `,
})
export class ArticleImage {
  src = input<string | null | undefined>();

  // Remember which picture failed, so a new src (e.g. moving to another article) gets a fresh try
  failedSrc = signal<string | null | undefined>(null);

  showPhoto = computed(() => !!this.src() && this.src() !== this.failedSrc());
}
