using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using ShapesLibrary.Abstract;

namespace ShapesLibrary.Shapes
{
    /// <summary>
    /// Клас Паралелограм
    /// </summary>
    public class Parallelogram : Shape
    {
        // Властивості
        public double Base { get; set; }      // Основа
        public double Side { get; set; }      // Бічна сторона
        public double Height { get; set; }    // Висота

        // Конструктор за замовчуванням
        public Parallelogram() : base()
        {
            Base = 1;
            Side = 1;
            Height = 1;
        }

        // Конструктор з параметрами
        public Parallelogram(double x, double y, double baseLength, double side, double height) : base(x, y)
        {
            if (baseLength <= 0)
                throw new ArgumentException("Основа повинна бути додатним числом");
            if (side <= 0)
                throw new ArgumentException("Бічна сторона повинна бути додатним числом");
            if (height <= 0)
                throw new ArgumentException("Висота повинна бути додатним числом");
            if (height > side)
                throw new ArgumentException("Висота не може бути більшою за бічну сторону");

            Base = baseLength;
            Side = side;
            Height = height;
        }

        /// <summary>
        /// Площа паралелограма: Base × Height
        /// </summary>
        public override double CalculateArea()
        {
            return Base * Height;
        }

        /// <summary>
        /// Периметр паралелограма: 2 × (Base + Side)
        /// </summary>
        public override double CalculatePerimeter()
        {
            return 2 * (Base + Side);
        }

        /// <summary>
        /// Тип фігури
        /// </summary>
        public override string GetShapeType()
        {
            return "Паралелограм";
        }

        /// <summary>
        /// Детальна інформація
        /// </summary>
        public override string GetDetailedInfo()
        {
            return $"Паралелограм:\n" +
                   $"  Позиція: ({X:F2}, {Y:F2})\n" +
                   $"  Основа: {Base:F2}\n" +
                   $"  Бічна сторона: {Side:F2}\n" +
                   $"  Висота: {Height:F2}\n" +
                   $"  Площа: {CalculateArea():F2}\n" +
                   $"  Периметр: {CalculatePerimeter():F2}";
        }

        /// <summary>
        /// Текстове представлення
        /// </summary>
        public override string ToString()
        {
            return $"Паралелограм (Основа={Base:F2}, Сторона={Side:F2}) | Площа: {CalculateArea():F2} | Периметр: {CalculatePerimeter():F2}";
        }
    }
}