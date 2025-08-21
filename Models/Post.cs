
    public class Post
    {
        public int Id { get; set; }
        public string Title { get; set; } = string.Empty;
        public string Content { get; set; } = string.Empty;

        //  1:N (Each Post belongs to one User)  // navigation property
        public int UserId { get; set; }
        public User? User { get; set; }

        //  M:N (A Post can have many Tags)  // navigation property
        public ICollection<PostTag> PostTags { get; set; } = new List<PostTag>();
    }

