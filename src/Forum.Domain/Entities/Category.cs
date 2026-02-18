using System;
using System.Collections.Generic;
using System.ComponentModel.DataAnnotations;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace Forum.Domain.Entities
{
    public class Category
    {
        public Guid CategoryId { get; set; }

        [Required, MaxLength(50)]
        public string Name { get; set; } = string.Empty;
        public string? Description { get; set; } = string.Empty;

        public ICollection<DiscussionThread> DiscussionThreads { get; set; } = new List<DiscussionThread>();
    }
}
