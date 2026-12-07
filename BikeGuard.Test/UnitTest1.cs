using Final_Project_BikeGuard.Models.Services;
using Final_Project_BikeGuard.Models;

namespace BikeGuard.Test;
    public class UnitTest1
    {
        [Fact]
        public void NorthernBoundary_IsInsideSafeZone()
        {
        // Arrange
        var home = new SafeZone(41.220, 41.222, -111.975, -111.973);

        // Act
        bool isInside = home.IsInside(41.222, -111.974);

        // Assert
        Assert.True(isInside);
        }

    [Fact]
    public void SouthernBoundary_IsInsideSafeZone()
    {
        // Arrange
        var home = new SafeZone(41.220, 41.222, -111.975, -111.973);
        // Act
        bool isInside = home.IsInside(41.220, -111.974);
        // Assert
        Assert.True(isInside);
    }

    [Fact]
    public void SouthOfBoundary_IsOutsideSafeZone()
    {
        // Arrange
        var home = new SafeZone(41.220, 41.222, -111.975, -111.973);
        // Act
        bool isInside = home.IsInside(41.219, -111.974);
        // Assert
        Assert.False(isInside);
    }

    [Fact]

    public void DisarmedBike_LeavingSafeZone_DoesNotRaiseAlert()
    {
        // Arrange
        bool isArmed = false;
        bool wasInside = true;
        bool isInside = false;
        // Act
        bool shouldRaiseAlert = AlertRule.ShouldRaiseAlert(isArmed, wasInside, isInside);
        // Assert
        Assert.False(shouldRaiseAlert);
    }

    [Fact]
    public void ArmedBike_LeavingSafeZone_RaisesAlert()
    {
        // Arrange
        bool isArmed = true;
        bool wasInside = true;
        bool isInside = false;
        // Act
        bool shouldRaiseAlert = AlertRule.ShouldRaiseAlert(isArmed, wasInside, isInside);
        // Assert
        Assert.True(shouldRaiseAlert);
    }
}

