
using NUnit.Framework;
using TRPO_Lab3.Lib;
using System;

namespace TRPO_Lab3.Tests
{
    public class CylinderCalculatorTests
    {
        private readonly CylinderCalculator calculator = new();

        // Проверка правильного вычисления
        [Test]
        public void CalculateSurfaceArea_ForRadius2Height5_Returns28Pi()
        {
            double expected = 28 * Math.PI;

            double actual =
                calculator.CalculateSurfaceArea(2, 5);

            Assert.That(
                actual,
                Is.EqualTo(expected).Within(0.0001));
        }

        // Проверка нулевого радиуса
        [Test]
        public void ZeroRadius_ThrowsException()
        {
            Assert.Throws<ArgumentOutOfRangeException>(
                () => calculator.CalculateSurfaceArea(0, 5));
        }

        // Проверка отрицательного радиуса
        [Test]
        public void NegativeRadius_ThrowsException()
        {
            Assert.Throws<ArgumentOutOfRangeException>(
                () => calculator.CalculateSurfaceArea(-2, 5));
        }

        // Проверка нулевой высоты
        [Test]
        public void ZeroHeight_ThrowsException()
        {
            Assert.Throws<ArgumentOutOfRangeException>(
                () => calculator.CalculateSurfaceArea(2, 0));
        }

        // Проверка отрицательной высоты
        [Test]
        public void NegativeHeight_ThrowsException()
        {
            Assert.Throws<ArgumentOutOfRangeException>(
                () => calculator.CalculateSurfaceArea(2, -5));
        }
    }
}
