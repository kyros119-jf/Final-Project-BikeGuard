using System;
using System.Collections.Generic;
using System.Text;

namespace Final_Project_BikeGuard.Models;
public static class AlertRule
{
    public static bool ShouldRaiseAlert(bool isArmed, bool wasInside, bool isInside)
    {
        // Alert once when an armed bike crosses from inside to outside.
        return isArmed && wasInside && !isInside;
    }
}