using Backend.Models;
using Backend.Repository;
using Microsoft.SemanticKernel;
using System.ComponentModel;

namespace Backend.Plugins;

//proxies calls to the IEmpolyeeRepository implementation so you can control the AI's access to the database
public class EmployeeDatabasePlugin(IEmployeeRepository employeeRepository) : IEmployeeRepository
{

    [KernelFunction("get_all")]
    [Description("get a list of all employees in the database")]
    [return: Description("list of employees as an IEnumerable")]
    public async Task<IEnumerable<Employee>> GetAllEmployeesAsync()
    {
        return await employeeRepository.GetAllEmployeesAsync();
    }


    [KernelFunction("create_new_employee")]
    [Description("Create a new employee adding it directly to the database")]
    [return: Description("Returns true if the operation was successful")]
    public Task<bool> CreateEmployee(
        [Description("Employee object to be stores in the database")] Employee employee)
    {
        return employeeRepository.CreateEmployee(employee);
    }


    [KernelFunction("get_employee_by_email")]
    [Description("get Employee with email")]
    [return: Description("returns the employee if its found from the database, if not it returns null")]
    public  Task<Employee?> GetEmployeeByEmailAsync(
        [Description("email of the employee to find")] string email)
    {
        return employeeRepository.GetEmployeeByEmailAsync(email);
    }


    [KernelFunction("get_employee_by_id")]
    [Description("get Employee by its id")]
    [return: Description("returns the employee if its found from the database, if not it returns null")]
    public  Task<Employee?> GetEmployeeByIdAsync(
        [Description("id of the employee to find")] int id)
    {
        return  GetEmployeeByIdAsync(id);
    }
}
