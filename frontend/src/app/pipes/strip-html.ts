import { Pipe, PipeTransform } from '@angular/core';

// Some RSS feeds (e.g. The Guardian) put HTML in the summary: "<p>Six months after...</p> <a href=...>Continue reading...</a>".
// This turns it into plain text so it can be shown safely and trimmed with line-clamp.
// Usage: {{ article.content | stripHtml }}
@Pipe({ name: 'stripHtml' })
export class StripHtmlPipe implements PipeTransform {
  transform(value: string | null | undefined): string {
    if (!value) return '';
    const text = new DOMParser().parseFromString(value, 'text/html').body.textContent ?? '';
    return text.replace(/Continue reading\.*\s*$/i, '').trim();
  }
}
