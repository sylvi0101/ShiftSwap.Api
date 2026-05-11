using System;

namespace ShiftSwap.Api.Models;
public class SwapRequest
{
	public int Id { get; set; }

    public int OfferedShiftId { get; private set; }
	public Shift? OfferedShift { get; set; }

    public int RequestedShiftId { get; private set; }
	public Shift? RequestedShift { get; set; }
	public SwapRequestStatus Status { get; set; }

    public SwapRequest(Shift offeredShift, Shift requestedShift, SwapRequestStatus status)
    {
        OfferedShift = offeredShift;
        RequestedShift = requestedShift;
        Status = status;
    }

#pragma warning disable CS8618
    protected SwapRequest()
    {
    }
#pragma warning restore CS8618
}
