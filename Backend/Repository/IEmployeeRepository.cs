using Backend.Models;

namespace Backend.Repository
{
    public interface IEmployeeRepository
    {
        Task<bool> CreateEmployee(Employee employee);
        Task<IEnumerable<Employee>> GetAllEmployeesAsync();
        Task<Employee?> GetEmployeeByEmailAsync(string email);
        Task<Employee?> GetEmployeeByIdAsync(int id);
    }
}