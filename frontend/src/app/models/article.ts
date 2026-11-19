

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