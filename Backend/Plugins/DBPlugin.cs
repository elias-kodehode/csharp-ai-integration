using Backend.Models;
using Backend.Repository;
using Microsoft.SemanticKernel;
using System.ComponentModel;
using System.ComponentModel.DataAnnotations;

namespace Backend.Plugins;

public class DBPlugin(EmployeeRepository employeeRepository, ILogger<DBPlugin> logger)
{
    [KernelFunction("create_new_employee"),
        Description("Create a new employee")]
    public async Task<string> CreateEmployee(
        [Description("Employees first name"), Required] string firstName,
        [Description("Employees last name"), Required] string lastName,
        [Description("Employees email address"), Required] string email)
    {

        logger.LogInformation("creating new employee with {name}, {lastname}, {email}", firstName, lastName, email);
        var result = await employeeRepository.CreateEmployee(
            new Employee
            {
                FirstName = firstName,
                LastName = lastName,
                Email = email
            });

        return result ? "success" : "fail";
    }

    [KernelFunction("get_all"), Description("get a list of all employees in the database")]
    [return: Description("list of employees as an IEnumerable")]
    public async Task<IEnumerable<Employee>> GetAllEmployees()
    {
        return await employeeRepository.GetAllEmployeesAsync();
    }

    [KernelFunction("run_sql_execute"), Description("execute sql on the database")]
    [return: Description("returns the number of affected rows")]
    public async Task<int> RunSql_Execute([Description("the sql to be executed")] string sql)
    {
        return await employeeRepository.ExecuteAsync(sql);
    }

}
