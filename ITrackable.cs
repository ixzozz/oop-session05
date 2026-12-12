using System;
using System.Collections.Generic;
using System.Text;

namespace SmartDeliveryManagementSystem
{
    public interface ITrackable
    {
        string GetTrackingStatus();
        void UpdateTrackingStatus(string newStatus);
    }
}