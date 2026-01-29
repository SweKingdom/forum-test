using System;
using System.Collections.Generic;
using System.ComponentModel.DataAnnotations;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace Forum.Domain.Entities
{
    public class Thread
    {
        public int ThreadId { get; set; }

        [Required, MaxLength(250)]
        public string Title { get; set; } = string.Empty;
        public Status Status { get; set; } 
        public DateTime CreatedAt { get; set; } = DateTime.Now;
        public string CreatedBy { get; set; } = string.Empty;
    }
    public enum Status
    {
        Open,
        Closed,
        Archived
    }
}
