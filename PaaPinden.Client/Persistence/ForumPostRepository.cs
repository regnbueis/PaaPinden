using Microsoft.EntityFrameworkCore;
using PaaPinden.Contracts;
using PaaPinden.Data;
using PaaPinden.Models;
using System.ComponentModel.DataAnnotations;

namespace PaaPinden.Persistence
{
    public class ForumPostRepository : IForumPostRepository
    {

        private readonly IDbContextFactory<PaaPindenContext> _factory;

        public ForumPostRepository(IDbContextFactory<PaaPindenContext> factory)
        {
            _factory = factory;
        }

        // PRE: forumPost and its Tags collection are not null. The caller has authorized creation and assigned the authenticated existing users ID.
        // Title and description must be at most 160 and 20,000 characters. Topic must be a defined enum value. An optional link must use HTTP or HTTPS.
        // tags must satisfy ForumPosts tag rules after normalization with at most five distinct tags.
        // POST: On success the post is saved with a new ID trimmed text and normalized unique tags. The supplied object contains the saved values.
        // invalid input is rejected before saving
        public async Task CreateAsync(ForumPost forumPost)
        {
            Validator.ValidateObject(forumPost, new ValidationContext(forumPost), true);
            if (string.IsNullOrWhiteSpace(forumPost.UserId) || !Enum.IsDefined(forumPost.Topic))
            {
                throw new ValidationException("Bruger og emne skal være angivet.");
            }

            if (forumPost.Title.Length > 160 || forumPost.Description.Length > 20000)
            {
                throw new ValidationException("Titel eller samtale er for lang.");
            }

            if (!string.IsNullOrWhiteSpace(forumPost.Link))
            {
                if (!Uri.TryCreate(forumPost.Link, UriKind.Absolute, out Uri? link)
                    || (link.Scheme != Uri.UriSchemeHttps && link.Scheme != Uri.UriSchemeHttp))
                {
                    throw new ValidationException("Opskriftslinket skal begynde med https:// eller http://.");
                }
            }

            List<string> tags = new List<string>();
            foreach (string value in forumPost.Tags)
            {
                string tag = ForumPost.NormalizeTag(value);
                if (!ForumPost.IsValidTag(tag))
                {
                    throw new ValidationException("Et tag må bestå af højst 30 bogstaver, tal, bindestreger eller understregninger.");
                }

                if (!tags.Contains(tag))
                {
                    tags.Add(tag);
                }
            }

            if (tags.Count > ForumPost.MaximumTagCount)
            {
                throw new ValidationException("Du kan tilføje højst fem tags.");
            }

            using PaaPindenContext _context = _factory.CreateDbContext();

            forumPost.Id = Guid.NewGuid().ToString();
            forumPost.Title = forumPost.Title.Trim();
            forumPost.Description = forumPost.Description.Trim();
            forumPost.Link = forumPost.Link?.Trim() ?? string.Empty;
            forumPost.Tags = tags;
            // Use the existing users foreign key without inserting the supplied user object
            forumPost.User = null;
            _context.ForumPosts.Add(forumPost);
            await _context.SaveChangesAsync();
        }

        public async Task DeleteAsync(string forumPostid)
        {
            using PaaPindenContext _context = _factory.CreateDbContext();

            ForumPost? forumPostToDelete = await _context.ForumPosts.FindAsync(forumPostid);
            if (forumPostToDelete == null) return;

            _context.ForumPosts.Remove(forumPostToDelete);
            await _context.SaveChangesAsync();
        }

        public async Task UpdateAsync(ForumPost forumPost)
        {
            using PaaPindenContext _context = _factory.CreateDbContext();

            ForumPost? forumPostToUpdate = await _context.ForumPosts.FindAsync(forumPost);
            if (forumPostToUpdate == null) return;

            forumPostToUpdate.Id = forumPost.Id;
            await _context.SaveChangesAsync();
        }

        public async Task<List<ForumPost>> GetAllAsync()
        {
            using PaaPindenContext _context = _factory.CreateDbContext();

            return await _context.ForumPosts
                .AsNoTracking()
                .Include(x => x.User)
                .ToListAsync();
        }

        public async Task<ForumPost?> GetByIdAsync(String id)
        {
            using PaaPindenContext _context = _factory.CreateDbContext();

            return await _context.ForumPosts
                .AsNoTracking()
                .Include(x => x.User)
                .FirstOrDefaultAsync(x => x.Id == id);
        }

        public async Task<List<ForumPost>> GetAllByUserIdAsync(String userId)
        {
            using PaaPindenContext _context = _factory.CreateDbContext();

            return await _context.ForumPosts
                .Where(x => x.UserId == userId)
                .ToListAsync();
        }
        public async Task<List<ForumPost>> GetAllByTopicAsync(ForumPostTopic forumPostTopic)
        {
            using PaaPindenContext _context = _factory.CreateDbContext();

            return await _context.ForumPosts
                .Where(x => x.Topic == forumPostTopic)
                .ToListAsync();
        }

        // PRE: tag is the search input; an optional leading '#' and surrounding whitespace are accepted. the database must be available for a valid tag search.
        // POST: Returns posts containing the complete normalized tag with their authors loaded. invalid input or no matches produces an empty list.
        // The search does not change any stored posts
        public async Task<List<ForumPost>> GetAllByTagAsync(string tag)
        {
            string normalizedTag = ForumPost.NormalizeTag(tag);
            if (!ForumPost.IsValidTag(normalizedTag))
            {
                return new List<ForumPost>();
            }

            using PaaPindenContext _context = _factory.CreateDbContext();

            var query = from forumPost in _context.ForumPosts.AsNoTracking().Include("User")
                        where forumPost.Tags.Contains(normalizedTag)
                        select forumPost;

            return await query.ToListAsync();
        }
    }
}
