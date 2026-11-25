export interface Article {
  id: string;
  title: string;
  content: string;
  link: string;
  imageUrl?: string;
  pubDate: string;
  source: string;
  category: string;
  storyId?: string;
}

export interface ArticleLocation {
  name: string;
  countryCode: string;
}

export interface ArticleEntity {
  name: string;
  count: number | null;
}

export interface ArticleToneMetric {
  label: string;
  value: number;
  displayValue: string;
}

export interface ArticleIntelligence {
  locations: ArticleLocation[];
  people: ArticleEntity[];
  organisations: ArticleEntity[];
  tone: ArticleToneMetric[];
}
