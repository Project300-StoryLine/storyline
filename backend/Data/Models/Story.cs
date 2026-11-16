using System.Text.Json;

namespace Data.Models
{
    public class Story
    {
        public Story()
        {
        }

        public Guid Id { get; set; } = Guid.NewGuid();
        public string Title { get; set; } = string.Empty;
        public string? Embedding { get; set; }
        public ICollection<Article> Articles { get; set; } = new List<Article>();

        public string? GetStoryCentroid()
        {
            float[][] vectors = Articles
                .Where(a => a.Embedding != null)
                .Select(a => JsonSerializer.Deserialize<float[]>(a.Embedding!))
                .Where(v => v != null)
                .Select(v => v!)
                .ToArray();

            if (vectors.Length == 0)
            {
                throw new ArgumentException("Vectors array cannot be null or empty.");
            }

            int dimension = vectors[0].Length;
            int numVectors = vectors.Length;

            float[] centroid = new float[dimension];

            // Add each vector value to the corresponding centroid index.
            for (int i = 0; i < numVectors; i++)
            {
                if (vectors[i].Length != dimension)
                {
                    throw new ArgumentException("All vectors must have the same dimension.");
                }

                for (int d = 0; d < dimension; d++)
                {
                    centroid[d] += vectors[i][d];
                }
            }

            // Calculate the mean of each centroid value.
            for (int d = 0; d < dimension; d++)
            {
                centroid[d] /= numVectors;
            }

            return JsonSerializer.Serialize(centroid);
        }
    }
}
