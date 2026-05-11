using System;

namespace ShiftSwap.Api.Models;
public class Shift
{
	public int Id { get; private set; }
	public DateTime Start { get; set; }
	public DateTime End { get; set; }

	public Employee Employee { get; set; }

    public Shift(DateTime start, DateTime end, Employee employee)
    {
        Start = start;
        End = end;
        Employee = employee;
    }

#pragma warning disable CS8618
    protected Shift()
    {
    }
#pragma warning restore CS8618
}
