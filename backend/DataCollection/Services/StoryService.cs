using Data;
using Data.Models;
using DataCollection.Services.StoryServices;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Text.Json;
using System.Threading.Tasks;

namespace DataCollection.Services
{
    public class StoryService
    {

        public static async Task AddArticleToStories(List<Story> stories, Article article, IIngestionDbContext db)
        {

            bool storyFound = false;
            if (stories.Count == 0)
            {
                CreateNewStory(stories, article, db);
                return;
            }

            foreach (Story story in stories)
            {
                if (story.Embedding != null && article.Embedding != null)
                {
                    float[] storyEmbedding = JsonSerializer.Deserialize<float[]>(story.Embedding);
                    float[] articleEmbedding = JsonSerializer.Deserialize<float[]>(article.Embedding);
                    SimilarityService similarityService = new SimilarityService();
                    double similarityScore = similarityService.CalculateSimilarity(storyEmbedding, articleEmbedding);
                    if (similarityScore > 0.7f) // Threshold for considering articles as part of the same story
                    {
                        story.Articles.Add(article);
                        story.Embedding = story.GetStoryCentroid();
                        article.Story = story;
                        storyFound = true;
                        break;
                    }
                }
            }

            if (!storyFound)
            {
                CreateNewStory(stories, article, db);
            }

        }

        private static void CreateNewStory(List<Story> stories, Article article, IIngestionDbContext db)
        {
            Story newStory = new Story();
            newStory.Title = article.Title;
            newStory.Articles.Add(article);
            newStory.Embedding = article.Embedding;
            article.Story = newStory;
            db.Stories.Add(newStory);
            stories.Add(newStory);
        }
    }
}
