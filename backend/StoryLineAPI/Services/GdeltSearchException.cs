namespace StoryLineAPI.Services
{
    // Thrown when a search cant go ahead, with a message thats safe to show the user
    // The endpoint catches it and sends back error with status 400
    public class GdeltSearchException : Exception
    {
        public GdeltSearchException(string message) : base(message)  { }
        public GdeltSearchException(string message, Exception inner) : base(message,inner) { }   
    }
}
