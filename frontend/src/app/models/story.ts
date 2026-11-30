import { Article } from './article';

// Mirrors backend/Data/Models/Story.cs (Embedding left out, the frontend doesn't use it).
// A Story is a group of articles about the same event, matched by the ingestion process.
export interface Story {
  id: string;
  title: string;        // headline of the first article in the story
  articles: Article[];
}
