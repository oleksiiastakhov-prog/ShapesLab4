using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using ShapesLibrary.Abstract;

namespace ShapesLibrary.Shapes
{
    /// <summary>
    /// Клас Коло
    /// </summary>
    public class Circle : Shape
    {
        // Властивості
        public double Radius { get; set; }

        // Конструктор за замовчуванням
        public Circle() : base()
        {
            Radius = 1;
        }

        // Конструктор з параметрами
        public Circle(double x, double y, double radius) : base(x, y)
        {
            if (radius <= 0)
                throw new ArgumentException("Радіус повинен бути додатним числом");

            Radius = radius;
        }

        /// <summary>
        /// Площа кола: π × r²
        /// </summary>
        public override double CalculateArea()
        {
            return Math.PI * Radius * Radius;
        }

        /// <summary>
        /// Периметр (довжина кола): 2 × π × r
        /// </summary>
        public override double CalculatePerimeter()
        {
            return 2 * Math.PI * Radius;
        }

        /// <summary>
        /// Тип фігури
        /// </summary>
        public override string GetShapeType()
        {
            return "Коло";
        }

        /// <summary>
        /// Детальна інформація
        /// </summary>
        public override string GetDetailedInfo()
        {
            return $"Коло:\n" +
                   $"  Центр: ({X:F2}, {Y:F2})\n" +
                   $"  Радіус: {Radius:F2}\n" +
                   $"  Площа: {CalculateArea():F2}\n" +
                   $"  Периметр: {CalculatePerimeter():F2}";
        }

        /// <summary>
        /// Текстове представлення
        /// </summary>
        public override string ToString()
        {
            return $"Коло (R={Radius:F2}) | Площа: {CalculateArea():F2} | Периметр: {CalculatePerimeter():F2}";
        }
    }
}