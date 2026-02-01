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
        public int ThreadId { get; set; }

        [Required, MaxLength(250)]
        public string Title { get; set; } = string.Empty;
        public Status Status { get; set; } 
        public DateTime CreatedAt { get; set; } = DateTime.Now;
        public int CategoryId { get; set; }
        public Category Category { get; set; } = null!;
        public int UserId { get; set; }
        public User User { get; set; } = null!;
        public ICollection<Post> Posts { get; set; } = new List<Post>();
    }
    public enum Status
    {
        Open,
        Closed,
        Archived
    }
}
