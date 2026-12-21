namespace AspCoreFirstApp.ViewModels
{
    public class RentalDetailsViewModel
    {
        public int Id { get; set; }
        public int CustomerId { get; set; }
        public string MovieName { get; set; } = "";
        public DateTime RentedAt { get; set; }
    }
}