import { Component, inject, signal } from '@angular/core';
import { Router, RouterLink, RouterLinkActive } from '@angular/router';

@Component({
  selector: 'app-header',
  imports: [RouterLink, RouterLinkActive],
  templateUrl: './header.html',
})

export class Header {

  private router = inject(Router);

  dark = signal(false);

  search(term: string) {
    if (term.trim()) {
      this.router.navigate(['/search'], { queryParams: { q: term.trim() } });
    }
  }

  toggleDark() {
    this.dark.update(d => !d);
    document.documentElement.classList.toggle('dark', this.dark());
  }
}