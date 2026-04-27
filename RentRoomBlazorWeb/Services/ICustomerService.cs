using RentRoomBlazorWeb.Models;

namespace RentRoomBlazorWeb.Services // ✅ ADD THIS
{
    public interface ICustomerService
    {
        IEnumerable<Customer> GetCustomers();
        IEnumerable<Customer> SearchCustomers(string search);
        void CreateCustomer(Customer customer);
        void EditCustomer(Customer customer);
        void RemoveCustomer(int id);
    }
}