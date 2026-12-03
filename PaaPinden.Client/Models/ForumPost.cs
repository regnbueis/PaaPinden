using PaaPinden.Contracts;
using PaaPinden.Data;
using System.ComponentModel.DataAnnotations;

namespace PaaPinden.Models
{
    public class ForumPost : IPost
    {
        public string Id { get; set; }
        [Required(ErrorMessage = "Skriv en titel.")]
        public string Title { get; set; }
        public byte[] Media { get; set; } = Array.Empty<byte>();
        public string MediaType { get; set; } = string.Empty;
        [Required(ErrorMessage = "Skriv din samtale.")]
        public string Description { get; set; }
        public int Likes { get; set; }
        public string? Link { get; set; }
        public string UserId { get; set; }
        public ApplicationUser? User { get; set; }
        public ForumPostTopic Topic { get; set; }
        public DateTime Created { get; set; }
        public List<Comment> Comments { get; set; }
    }

    public enum ForumPostTopic
    {
        Techniques,
        Yarn,
        Needles,
        Help,
        FullPatern,
        Tips,
        ChartPattern
    }
}
