namespace ForumParser.DbLibrary
{
    public class ForumMessage
    {
        public long Id { get; set; }
        public string Name { get; set; } = string.Empty;
        public string Message { get; set; } = string.Empty;
    }
}