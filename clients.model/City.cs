using System;
using System.Collections.Generic;
using System.ComponentModel.DataAnnotations;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace Clients.Model
{
    public class City
    {
        public int Id { get; set; } 

        // FirstName validation
        [Required(ErrorMessage = "First name is required")]
        [MinLength(2, ErrorMessage = "City name name must be at least 2 characters long")]
        [MaxLength(20, ErrorMessage = "City name must be: maximum 20 characters long")]
        [RegularExpression(@"^[a-zA-Z]+$", ErrorMessage = "First name must contain only English letters")]
        public string Name { get; set; }

        public City()
        {
        }

        public City(int id, string name)
        {
            Id = id;
            Name = name;
        }
        public override string ToString() { return Name; }
    }
}
