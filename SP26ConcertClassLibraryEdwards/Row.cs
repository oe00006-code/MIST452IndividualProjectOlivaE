using System;
using System.Collections.Generic;
using System.ComponentModel.DataAnnotations;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace SP26ConcertClassLibraryEdwards
{
    public class Row
    {
        [Key]
        public int RowID { get; set; }
        [Required]
        public string Name { get; set; }

        [Required]
        public Section Section { get; set; }
        public List<Seat> Seats { get; set; } = new List<Seat>();

        public Row(Section section, string name)
        {
            this.Section = section;
            this.Name = name;
        }

        public Row()
        {
            
        }
    }
}
