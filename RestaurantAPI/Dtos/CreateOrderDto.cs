using System.ComponentModel.DataAnnotations;
namespace RestaurantAPI.Dtos
{
    public class CreateOrderDto
    {
        public int Id { get; set; }
        [Required, Range(1, 14)] //Restaurace má 14 stolů, každý má 4 místa - důležitý
        public int TableId { get; set; }
        public DateTime CreatedAt { get; set; } //nastavuje program
        [Required, Range(1,4)]
        public int GuestCount { get; set; }
        public string Status { get; set; } = string.Empty; //program by měl každou novou objednávku nastavit na "open"
        public DateTime? PaidAt { get; set; }//taky program
        [Required]
        public double TotalPrice { get; set; }
    }
}
