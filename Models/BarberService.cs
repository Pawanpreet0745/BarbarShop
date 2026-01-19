namespace BarbersShop.Models
{
    public class BarberService
    {
        public int Id { get; set; }

        public int BarberId { get; set; }
   
        public string ServiceName { get; set; }


        public decimal Price { get; set; }              
        public int DurationInMinutes { get; set; }      

        public bool IsActive { get; set; }
    }
}