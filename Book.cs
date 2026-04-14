using System.ComponentModel.DataAnnotations;

namespace Tapshiriq_7.Models
{
    public class Book
    {
        public int Id { get; set; }

        [Required(ErrorMessage = "Kitabın adı mütləqdir")]
        public string Title { get; set; }

        [Required(ErrorMessage = "Müəllif qeyd edilməlidir")]
        public string Author { get; set; }

        [Required(ErrorMessage = "ISBN boş ola bilməz")]
        public string ISBN { get; set; }

        public decimal Price { get; set; }
    }
}