using System;
using System.Collections.Generic;
using System.Text;


namespace ChatSphere.Domain.Enums
{
    public enum MessageStatus
    {
        Sent = 0,       // Message left the sender
        Delivered = 1,  // Reached the recipient's device
        Read = 2        // Recipient opened/saw it
    }
    
}
