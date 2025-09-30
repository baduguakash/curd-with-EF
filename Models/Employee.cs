using System;
using System.Collections.Generic;

namespace EmpEfCurd.Models;

public partial class Employee
{
    public int Empid { get; set; }

    public string? EmpName { get; set; }

    public string? Email { get; set; }

    public int? Mobile { get; set; }
}
