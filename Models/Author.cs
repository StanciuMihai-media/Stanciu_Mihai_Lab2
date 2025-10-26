using System.Collections.Generic;
using System.ComponentModel.DataAnnotations;

namespace Stanciu_Mihai_Lab2.Models
{
    public class Author
    {
        public int ID { get; set; }

        [Display(Name = "First Name")]
        public string FirstName { get; set; }

        [Display(Name = "Last Name")]
        public string LastName { get; set; }

        [Display(Name = "Full Name")]
        public string FullName
        {
            get
            {
                return $"{LastName} {FirstName}";
            }
        }

        public ICollection<Book> Books { get; set; } = new List<Book>();
    }
}
