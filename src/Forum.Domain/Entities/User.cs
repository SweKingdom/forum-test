using System;
using System.Collections.Generic;
using System.ComponentModel;
using System.ComponentModel.DataAnnotations;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace Forum.Domain.Entities
{
    public class User
    {
        public int UserId { get; set; }

        [Required, MaxLength(150)]
        public string UserName { get; set; } = string.Empty;

        [Required, MaxLength(200)]
        public string Email { get; set; } = string.Empty;
        [Required]
        public string Password { get; set; } = string.Empty;

        public Role Role { get; set; } = 0;

        public DateTime CreatedAt { get; set; } = DateTime.Now;

        public DateTime LastSeen { get; set; } = DateTime.Now;

        public ICollection<DiscussionThread> DiscussionThreads { get; set; } = new List<DiscussionThread>();

    }
    public enum Role
    {
        User,
        Admin
    }
}
