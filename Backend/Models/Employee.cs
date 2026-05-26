using System.ComponentModel;
using System.Text.Json.Serialization;

namespace Backend.Models;

public class Employee
{
    [JsonIgnore]
    public int EmployeeID { get;set;  }

    [JsonPropertyName("firstName")]
    [Description("First name of employee")]
    public string FirstName { get; set; } = "";


    [JsonPropertyName("lastName")]
    [Description("Last name of employee")]
    public string LastName { get; set; } = "";


    [JsonPropertyName("email")]
    [Description("Email of employee")]
    public string Email { get; set; } = "";
}