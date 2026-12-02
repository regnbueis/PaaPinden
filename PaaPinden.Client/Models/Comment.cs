using PaaPinden.Data;

namespace PaaPinden.Models
{
    public class Comment
    {
        public string Id { get; set; }
        public string Text { get; set; }
        public int Likes { get; set; }
        public DateTime Created { get; set; }

        public ApplicationUser? User { get; set; }
        public string UserId { get; set; }

        public FeedPost? FeedPost { get; set; }
        public string? FeedPostId { get; set; }

        public ForumPost? ForumPost { get; set; }
        public string? ForumPostId { get; set; }

    }
}
