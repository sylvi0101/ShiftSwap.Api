using System;

namespace ShiftSwap.Api.Models;
public class Employee
{
	public int Id { get; private set; }
	public string FirstName { get; set; }
	public string LastName { get; set; }
    public List<Shift> Shifts { get; set; } = new();

    public Employee(string firstName, string lastName)
    {
        FirstName = firstName;
        LastName = lastName;
    }

#pragma warning disable CS8618
    protected Employee()
    {
    }
#pragma warning restore CS8618
}
