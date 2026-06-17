using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace ReviewPlatform.Models
{
    public class User
    {
        public int Id { get; set; }

        public string Login { get; set; } = "";

        public string Password { get; set; } = "";

        public string FullName { get; set; } = "";

        public int RoleId { get; set; }

        public Role? Role { get; set; }

        public ICollection<Review> Reviews { get; set; } = new List<Review>();

        public ICollection<ModerationLog> ModerationLogs { get; set; } = new List<ModerationLog>();
    }
}
