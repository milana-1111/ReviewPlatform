using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace ReviewPlatform.Models
{
    public class ModerationLog
    {
        public int Id { get; set; }

        public int ReviewId { get; set; }

        public Review? Review { get; set; }

        public int ModeratorId { get; set; }

        public User? Moderator { get; set; }

        public string Action { get; set; } = "";

        public DateTime ActionDate { get; set; }
    }
}
