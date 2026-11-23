import { Routes } from '@angular/router';
import { Home } from './pages/home/home';
import { AdvancedSearch } from './pages/advanced-search/advanced-search';
import { SearchResults } from './pages/search-results/search-results';
import { ArticlePage } from './pages/article/article';
import { Person } from './pages/person/person';
import { AdvancedResults } from './pages/advanced-results/advanced-results';


export const routes: Routes = [
    { path: '', component: Home },
    { path: 'advanced-search', component: AdvancedSearch },
    { path: 'search', component: SearchResults },
    { path: 'search/advanced', component: AdvancedResults },
    { path: 'article/:id', component: ArticlePage },
    { path: 'person/:id', component: Person },
    { path: '**', redirectTo: '' }
];
