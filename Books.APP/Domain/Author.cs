using CORE.APP.Domain;
using System.ComponentModel.DataAnnotations;

namespace Books.APP.Domain
{
    public class Author : Entity
    {
        [StringLength(50)]
        public string FirstName { get; set; }

        [StringLength(50)]
        public string LastName { get; set; }

        public List<Book> Books { get; set; } = new List<Book>();

    }
}
