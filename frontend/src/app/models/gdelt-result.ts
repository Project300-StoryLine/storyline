// Mirrors backend/StoryLineAPI/Models. Keep the field names in sync with the C# classes
// (ASP.NET sends JSON in camelCase, so Title -> title, PublishedAt -> publishedAt).

// GdeltSearchRequest.cs
export interface GdeltSearchRequest {
  keywords?: string;
  person?: string;
  organisation?: string;
  topic?: string;          // one of GDELT_TOPICS
  sources: string[];       // domains from GDELT_SOURCES; empty = all approved sources
  fromDate: string;        // yyyy-mm-dd
  toDate: string;          // yyyy-mm-dd
}

// GdeltArticle.cs
export interface GdeltArticle {
  title: string;           // backend falls back to the URL when GDELT has no title
  url: string;
  imageUrl?: string | null;
  sourceName: string;      // domain, e.g. "rte.ie"
  publishedAt: string;     // ISO date
  people: string[];
  organisations: string[];
  tone: number;            // below 0 = negative, above 0 = positive
}

// GdeltSearchResult.cs
export interface GdeltSearchResponse {
  results: GdeltArticle[];
  count: number;
  bytesProcessed: number;
}
