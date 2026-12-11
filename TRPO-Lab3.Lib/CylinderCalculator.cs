
using System;

namespace TRPO_Lab3.Lib
{
    public class CylinderCalculator
    {
        public double CalculateSurfaceArea(double radius, double height)
        {
            if (radius <= 0)
            {
                throw new ArgumentOutOfRangeException(
                    nameof(radius),
                    "Радиус должен быть больше нуля.");
            }

            if (height <= 0)
            {
                throw new ArgumentOutOfRangeException(
                    nameof(height),
                    "Высота должна быть больше нуля.");
            }

            return 2 * Math.PI * radius * (radius + height);
        }
    }
}
