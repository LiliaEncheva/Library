using System.ComponentModel.DataAnnotations;
using Library.Data.Entities;

namespace Library.ViewModels
{
    public class LibraryViewModel
    {
        public int? Id { get; set; }

        [StringLength(50, MinimumLength = 5)]
        public string Name { get; set; }
        [StringLength(60, MinimumLength = 10)]
        public string Author { get; set; }
        [StringLength(60)]
        public string Publisher { get; set; }

        public void MapTo(Book entity)
        {
            entity.Name = Name;
            entity.Author = Author;
            entity.Publisher = Publisher;
        }
        public void MapFrom(Book entity)
        {
            Id = entity.Id;
            Name = entity.Name;
            Author = entity.Author;
            Publisher = entity.Publisher;
        }
    }
}
