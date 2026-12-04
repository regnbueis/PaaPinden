using Microsoft.AspNetCore.SignalR;
using PaaPinden.Contracts;
using PaaPinden.Data;
using PaaPinden.Models;
using PaaPinden.ViewModels;

namespace PaaPinden
{
    public class CommentHub : Hub
    {
        private readonly ICommentsRepository _commentsRepository;
        
        public CommentHub(ICommentsRepository commentsRepository)
        {
            _commentsRepository = commentsRepository;
        }

        public async Task SendMessage(CommentViewModel commentViewModel)
        {
            Comment comment = new Comment
            {
                Text = commentViewModel.Text,
                Likes = commentViewModel.Likes,
                Created = commentViewModel.Created,
                UserId = commentViewModel.UserId,
                FeedPostId = commentViewModel.FeedPostId,
                ForumPostId = commentViewModel.ForumPostId
            };

            await _commentsRepository.CreateAsync(comment);
            await Clients.All.SendAsync("ReceiveMessage", commentViewModel);
        }
    }
}
