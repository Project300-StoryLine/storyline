using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using AllMiniLmL6V2Sharp;
namespace DataCollection.Services.StoryServices
{
    public class EmbeddingService : IDisposable
    {
        private readonly AllMiniLmL6V2Embedder _embedder;

        public EmbeddingService()
        {
            _embedder = new AllMiniLmL6V2Embedder();
        }

        public float[] GetEmbedding(string text)
        {
            return _embedder
                .GenerateEmbedding(text).ToArray();
        }

        public void Dispose()
        {
            _embedder.Dispose();
        }

    }
}
