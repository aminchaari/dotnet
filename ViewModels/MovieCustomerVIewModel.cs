using AspCoreFirstApp.Models;

namespace AspCoreFirstApp.ViewModels
{
    public class MovieCustomerViewModel
    {
        public Movie Movie{ get; set;} = new();
        public List<Customer> Customers { get;set;} = new();
    }
}
