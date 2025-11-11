using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace Lab2.Test;
public class Lab2Tests
{
    [Fact]
    public void NewMeter_ShouldStartWithZeroMinutes()
    {
        // Arrange
        var meter = new ParkingMeter();

        // Act
        var result = meter.RemainingMinutes;

        // Assert
        Assert.Equal(0, result);
    }
    [Fact]
    public void AddTime_ShouldIncreaseRemainingMinutes()
    {
        // Arrange
        var meter = new ParkingMeter();

        // Act
        meter.AddTime(30);

        // Assert
        Assert.Equal(30, meter.RemainingMinutes);
    }
    [Fact]
    public void AddTime_NegativeValue_ShouldThrowException()
    {
        // Arrange
        var meter = new ParkingMeter();

        // Act & Assert
        Assert.Throws<ArgumentException>(() => meter.AddTime(-15));
    }
    [Fact]
    public void Tick_ShouldDecreaseRemainingMinutes()
    {
        // Arrange
        var meter = new ParkingMeter();
        meter.AddTime(10);

        // Act
        meter.Tick(5);

        // Assert
        Assert.Equal(5, meter.RemainingMinutes);
    }
    [Fact]
    public void IsExpired_ShouldBeTrue_WhenTimeIsZero()
    {
        // Arrange
        var meter = new ParkingMeter();

        // Act
        var isExpired = meter.IsExpired;

        // Assert
        Assert.True(isExpired);
    }
}