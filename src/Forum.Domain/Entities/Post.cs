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
        public Guid PostId { get; set; }

        [Required, MaxLength(5000)]
        public string Content { get; set; } = string.Empty;
        public DateTime CreatedAt { get; set; } = DateTime.UtcNow;
        public Guid ThreadId { get; set; }
        public DiscussionThread DiscussionThreads { get; set; } = null!;
        public Guid UserId { get; set; }        
        public ICollection <Comment> Comments { get; set; } = new List<Comment>();
    }
}
