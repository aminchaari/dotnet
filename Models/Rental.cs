namespace AspCoreFirstApp.Models
{
    public class Rental
    {
        public int Id { get; set;}
        public int MovieId { get; set; } 
        public int CustomerId { get; set; } 
        public string RentedAt { get; set; } = string.Empty;
        public Customer? customer { get; set; }
        // not on the same database !!!! public Movie? movie { get; set; }
    }
}