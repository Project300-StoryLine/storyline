export interface Article {
  id: string;
  title: string;
  content: string;
  link: string;
  imageUrl?: string;
  sharingImage?: string | null;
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
  // Not shown: in GDELT this number is where the name appears in the text (character offset),
  // not how many times it's mentioned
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

export interface RelatedArticle {
  id: string;
  headline: string;
  description: string;
  image: string | null;
  publisher: string;
  publishedAtUtc: string;
  articleUrl: string;
  themes: string[];
  score: number;
  sharedThemes: string[];
  sharedPeople: string[];
  sharedOrganisations: string[];
  sharedLocations: string[];
  sharedCityNames: string[];
  sharedCountryCodes: string[];
}