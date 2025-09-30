using System;
using System.Collections.Generic;

namespace EmpEfCurd.Models;

public partial class Employeeinfo
{
    public int Empid { get; set; }

    public string? Designation { get; set; }

    public string? Qualification { get; set; }

    public string? Adress { get; set; }

    public string? City { get; set; }

    public string? State { get; set; }

    public string? Country { get; set; }
}
