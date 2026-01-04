using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace ShapesLibrary.Abstract
{
    /// <summary>
    /// Абстрактний базовий клас для всіх фігур на площині
    /// </summary>
    public abstract class Shape
    {
        // Властивості
        public double X { get; set; }  // Координата X
        public double Y { get; set; }  // Координата Y

        // Конструктор за замовчуванням
        protected Shape()
        {
            X = 0;
            Y = 0;
        }

        // Конструктор з параметрами
        protected Shape(double x, double y)
        {
            X = x;
            Y = y;
        }

        // Абстрактні методи (повинні бути реалізовані у похідних класах)

        /// <summary>
        /// Обчислення площі фігури
        /// </summary>
        public abstract double CalculateArea();

        /// <summary>
        /// Обчислення периметру фігури
        /// </summary>
        public abstract double CalculatePerimeter();

        /// <summary>
        /// Назва типу фігури
        /// </summary>
        public abstract string GetShapeType();

        /// <summary>
        /// Текстове представлення фігури
        /// </summary>
        public override string ToString()
        {
            return $"{GetShapeType()} | Площа: {CalculateArea():F2} | Периметр: {CalculatePerimeter():F2}";
        }

        /// <summary>
        /// Отримання детальної інформації про фігуру
        /// </summary>
        public abstract string GetDetailedInfo();
    }
}