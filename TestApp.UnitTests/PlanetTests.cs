using NUnit.Framework;

using System;

namespace TestApp.UnitTests;

public class PlanetTests
{
    // TODO: finish test
    [Test]
    public void Test_CalculateGravity_ReturnsCorrectCalculation()
    {
        // Arrange
        Planet earth = new Planet("Earth", 12742, 149600000, 1);
        double mass = 1000;
        double radius = earth.Diameter / 2.0;
        double expectedGravity = mass * 6.67430e-11 / (radius * radius);

        // Act
        double actualGravity = earth.CalculateGravity(mass);

        // Assert
        Assert.That(actualGravity, Is.EqualTo(expectedGravity).Within(1e-12));
    }

    [Test]
    public void Test_GetPlanetInfo_ReturnsCorrectInfo()
    {
        // Arrange
        Planet mars = new Planet("Mars", 6779, 227900000, 2);

        string expectedInfo =
@"Planet: Mars
Diameter: 6779 km
Distance from the Sun: 227900000 km
Number of Moons: 2";

        // Act
        string actualInfo = mars.GetPlanetInfo();

        // Assert
        Assert.That(actualInfo, Is.EqualTo(expectedInfo));
    }
}
