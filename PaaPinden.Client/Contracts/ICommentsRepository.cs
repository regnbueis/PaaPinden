using PaaPinden.Models;

namespace PaaPinden.Contracts
{
    public interface ICommentsRepository
    {
        Task CreateAsync(Comment comment);
        Task DeleteAsync(string commentId);
        Task UpdateAsync(Comment comment);
        Task<Comment?> GetByIdAsync(string commentId);
        Task<List<Comment>> GetAllByUserIdAsync(string userId);
    }
}
