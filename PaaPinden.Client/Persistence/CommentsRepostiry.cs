using Microsoft.EntityFrameworkCore;
using PaaPinden.Contracts;
using PaaPinden.Data;
using PaaPinden.Models;

namespace PaaPinden.Persistence
{
    public class CommentsRepostiry : ICommentsRepository
    {
        private readonly IDbContextFactory<PaaPindenContext> _factory;

        public CommentsRepostiry(IDbContextFactory<PaaPindenContext> factory)
        {
            _factory = factory;
        }

        public async Task CreateAsync(Comment comment)
        {
            using PaaPindenContext _context = _factory.CreateDbContext();

            comment.Id = Guid.NewGuid().ToString();
            comment.Created = DateTime.Now;
            _context.Comments.Add(comment);
            await _context.SaveChangesAsync();
        }

        public async Task DeleteAsync(string commentId)
        {
            using PaaPindenContext _context = _factory.CreateDbContext();

            Comment? commentToDelete = await _context.Comments.FindAsync(commentId);
            if (commentToDelete == null) return;

            _context.Comments.Remove(commentToDelete);
            await _context.SaveChangesAsync();
        }

        public async Task<List<Comment>> GetAllByUserIdAsync(string userId)
        {
            using PaaPindenContext _context = _factory.CreateDbContext();

            return await _context.Comments
                .Where(x => x.UserId == userId)
                .Include(x => x.User)
                .Include(x => x.FeedPost)
                .Include(x => x.ForumPost)
                .ToListAsync();

        }

        public async Task<Comment?> GetByIdAsync(string commentId)
        {
            using PaaPindenContext _context = _factory.CreateDbContext();

            return await _context.Comments
                .Where(x => x.Id == commentId)
                .FirstOrDefaultAsync();
        }

        public async Task UpdateAsync(Comment comment)
        {
            using PaaPindenContext _context = _factory.CreateDbContext();

            Comment? commentToUpdate = await GetByIdAsync(comment.Id);
            if (commentToUpdate == null) return;

            commentToUpdate.Text = comment.Text;
            commentToUpdate.Likes = comment.Likes;
            _context.Comments.Update(commentToUpdate);

            await _context.SaveChangesAsync();
        }
    }
}
