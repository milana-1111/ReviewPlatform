using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace ReviewPlatform.Models
{
    public class Review
    {
        public int Id { get; set; }

        public int UserId { get; set; }

        public User? User { get; set; }

        public int PlaceProductId { get; set; }

        public PlaceProduct? PlaceProduct { get; set; }

        public int Rating { get; set; }

        public string ReviewText { get; set; } = "";

        public DateTime ReviewDate { get; set; }

        public string Status { get; set; } = "";
    }
}
