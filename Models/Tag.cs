
public class Tag
{
    public int Id { get; set; }
    public string Name { get; set; } = string.Empty;

    //  M:N (A Tag can belong to many Posts)  // navigation property
    public ICollection<PostTag> PostTags { get; set; } = new List<PostTag>();
}

