using System;
using System.Collections.Generic;
using System.ComponentModel.DataAnnotations;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace Forum.Domain.Entities
{
    public class Post
    {
        public int PostId { get; set; }

        [Required, MaxLength(500)]
        public string Content { get; set; } = string.Empty;
        public DateTime CreatedAt { get; set; } = DateTime.UtcNow;
        public int ThreadId { get; set; }
        public DiscussionThread DiscussionThreads { get; set; } = null!;
        public int UserId { get; set; }
        public User User { get; set; } = null!;
        public ICollection <Comment> Comments { get; set; } = new List<Comment>();
    }
}
