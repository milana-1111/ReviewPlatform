using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace ReviewPlatform.Models
{
    public class PlaceProduct
    {
        public int Id { get; set; }

        public string Name { get; set; } = "";

        public string Description { get; set; } = "";

        public string Category { get; set; } = "";

        public double AverageRating { get; set; }

        public ICollection<Review> Reviews { get; set; } = new List<Review>();
    }
}
