namespace Dewi.Models
{
    public class BlogImage:BaseEntity
    {
        public string Image { get; set; }
        public Blog Blog { get; set; }
        public int BlogId { get; set; }
        public bool IsMain { get; set; } = false;
    }
}
