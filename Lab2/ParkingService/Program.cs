// See https://aka.ms/new-console-template for more information
using Lab2.Test;

ParkingMeter Car1 = new ParkingMeter();
Console.WriteLine("Start test");
Console.WriteLine("Initial time, in minutes:" + Car1.RemainingMinutes);
Car1.AddTime(60);
Console.WriteLine("Addded 60 minutes to initial time.");
Console.WriteLine("New time, in minutes:" + Car1.RemainingMinutes);
Car1.Tick(15);
Console.WriteLine("15 minutes passed.");
Console.WriteLine("New time, in minutes:" + Car1.RemainingMinutes);
Console.WriteLine("Is parking expired? " + Car1.IsExpired);
Car1.Tick(45);
Console.WriteLine("New time, in minutes:" + Car1.RemainingMinutes);
Console.WriteLine("Is parking expired? " + Car1.IsExpired);