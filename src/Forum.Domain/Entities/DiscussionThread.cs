using System;
using System.Collections.Generic;
using System.ComponentModel.DataAnnotations;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace Forum.Domain.Entities
{
    public class DiscussionThread
    {
        public Guid ThreadId { get; set; }

        [Required, MaxLength(150)]
        public string Title { get; set; } = string.Empty;
        public Status Status { get; set; } 
        public DateTime CreatedAt { get; set; } = DateTime.Now;
        public Guid CategoryId { get; set; }
        public Category Category { get; set; } = null!;
        public Guid UserId { get; set; }        
        public ICollection<Post> Posts { get; set; } = new List<Post>();
    }
    public enum Status
    {
        Open,
        Closed,
        Archived
    }
}
