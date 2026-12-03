using PaaPinden.Data;
using PaaPinden.Models;

namespace PaaPinden.Contracts
{
    public interface IPost
    {
        string Id { get; set; }
        Byte[] Media { get; set; }
        string MediaType { get; set; }
        string Description { get; set; }
        int Likes { get; set; }
        string Link { get; set; }

        DateTime Created { get; set; }
        string UserId { get; set; }
        ApplicationUser? User { get; set; }
        List<Comment> Comments { get; set; }
    }
}
