using System;
using System.Collections.Generic;
using System.Text;

namespace BidStack.Domain.Enums
{
    public enum PayStatus
    {
        Pending = 0,
        Completed = 1,
        Failed = 2,
        Refunded = 3,   
    }
}
