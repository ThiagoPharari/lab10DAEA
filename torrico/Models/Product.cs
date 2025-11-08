using System.ComponentModel.DataAnnotations;

namespace torrico.Models
{
    public class Product
    {
        [Key]
        public int IdProducts { get; set; }
        public string Name { get; set; }
        public float Price { get; set; }
        public bool IsActive { get; set; }
    }
}
