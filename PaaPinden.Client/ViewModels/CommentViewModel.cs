using PaaPinden.Data;
using PaaPinden.Models;

namespace PaaPinden.ViewModels
{
    public class CommentViewModel
    {
        public string Id { get; set; }
        public string Text { get; set; }
        public int Likes { get; set; }
        public DateTime Created { get; set; }

        public string UserId { get; set; }
        public string Username { get; set; }

        public string? FeedPostId { get; set; }
        public string? ForumPostId { get; set; }
    }
}
