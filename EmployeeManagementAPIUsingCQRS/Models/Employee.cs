using System;
using System.Collections.Generic;

namespace EmployeeManagementAPIUsingCQRS.Models;

public partial class Employee
{
    public int Id { get; set; }

    public string? FirstName { get; set; } = null!;

    public string? LastName { get; set; } = null!;

    public string? Email { get; set; } = null!;

    public string? Department { get; set; } = null!;

    public decimal Salary { get; set; }

    public DateTime DateOfJoining { get; set; }

    public bool IsActive { get; set; }
}
