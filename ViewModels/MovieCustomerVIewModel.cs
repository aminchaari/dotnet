using AspCoreFirstApp.Models;

namespace AspCoreFirstApp.ViewModels
{
    public class MovieCustomerViewModel
    {
        public int Id { get; set; }
        public string Name { get; set;} = "";
        public string? Email { get; set;}
        public string MembershipType { get; set;} = "";
        public int DiscountPercent { get; set;}
    }
}
