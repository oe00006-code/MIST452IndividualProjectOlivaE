using System;
using System.Collections.Generic;
using System.ComponentModel.DataAnnotations;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace SP26ConcertClassLibraryEdwards
{
    public class Genre
    {
        [Key]
        public int GenreID { get; set; }
        public string Name { get; set; }
        public List<Artist> Artist {  get; set; } = new List<Artist>();
        public Genre(string name)
        {
            this.Name = name; 
        }

    }
}
