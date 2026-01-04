using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using ShapesLibrary.Abstract;

namespace ShapesLibrary.Shapes
{
    /// <summary>
    /// Клас Прямокутник
    /// </summary>
    public class Rectangle : Shape
    {
        // Властивості
        public double Width { get; set; }
        public double Height { get; set; }

        // Конструктор за замовчуванням
        public Rectangle() : base()
        {
            Width = 1;
            Height = 1;
        }

        // Конструктор з параметрами
        public Rectangle(double x, double y, double width, double height) : base(x, y)
        {
            if (width <= 0)
                throw new ArgumentException("Ширина повинна бути додатним числом");
            if (height <= 0)
                throw new ArgumentException("Висота повинна бути додатним числом");

            Width = width;
            Height = height;
        }

        /// <summary>
        /// Площа прямокутника: Width × Height
        /// </summary>
        public override double CalculateArea()
        {
            return Width * Height;
        }

        /// <summary>
        /// Периметр прямокутника: 2 × (Width + Height)
        /// </summary>
        public override double CalculatePerimeter()
        {
            return 2 * (Width + Height);
        }

        /// <summary>
        /// Тип фігури
        /// </summary>
        public override string GetShapeType()
        {
            return "Прямокутник";
        }

        /// <summary>
        /// Детальна інформація
        /// </summary>
        public override string GetDetailedInfo()
        {
            return $"Прямокутник:\n" +
                   $"  Позиція: ({X:F2}, {Y:F2})\n" +
                   $"  Ширина: {Width:F2}\n" +
                   $"  Висота: {Height:F2}\n" +
                   $"  Площа: {CalculateArea():F2}\n" +
                   $"  Периметр: {CalculatePerimeter():F2}";
        }

        /// <summary>
        /// Текстове представлення
        /// </summary>
        public override string ToString()
        {
            return $"Прямокутник ({Width:F2}×{Height:F2}) | Площа: {CalculateArea():F2} | Периметр: {CalculatePerimeter():F2}";
        }
    }
}