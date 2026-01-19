namespace BarbersShop.Models
{
    public class BarberShop
    {
        public int Id { get; set; }
        public string? ShopName { get; set; }


        public string? Address { get; set; }
    
        public string? CountryName { get; set; }
        public string? CityName { get; set; }
        public string? StateName { get; set; }   

        public string? latitude { get; set;}

        public string? longitude { get; set;}
        public TimeSpan OpenTime { get; set; }
        public TimeSpan CloseTime { get; set; }
        public int BarberId { get; set; }

        public int IsActive { get; set; }   

        public string? IdentityCard { get; set; }       
    }
}
