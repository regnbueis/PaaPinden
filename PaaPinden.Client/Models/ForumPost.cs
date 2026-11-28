using PaaPinden.Contracts;
using PaaPinden.Data;
using System.ComponentModel.DataAnnotations;
using System.Text;

namespace PaaPinden.Models
{
    public class ForumPost : IPost
    {
        public const int MaximumTagCount = 5;
        public const int MaximumTagLength = 30;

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
        public List<string> Tags { get; set; } = new List<string>();

        public static string NormalizeTag(string? value)
        {
            return (value ?? string.Empty).Trim().TrimStart('#').Normalize(NormalizationForm.FormC).ToLowerInvariant();
        }

        public static bool IsValidTag(string value)
        {
            if (value.Length == 0 || value.Length > MaximumTagLength)
            {
                return false;
            }

            foreach (char character in value)
            {
                if (!char.IsLetterOrDigit(character) && character != '-' && character != '_')
                {
                    return false;
                }
            }

            return true;
        }

        public static string GetTagSearchUrl(string tag)
        {
            return "/forum?tag=" + Uri.EscapeDataString(NormalizeTag(tag));
        }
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
