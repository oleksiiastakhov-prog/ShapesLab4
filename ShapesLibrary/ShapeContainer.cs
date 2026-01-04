using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using ShapesLibrary.Abstract;

namespace ShapesLibrary
{
    /// <summary>
    /// Контейнер для зберігання фігур
    /// </summary>
    public class ShapeContainer
    {
        // Список фігур (використовуємо стандартний контейнер List)
        private List<Shape> shapes;

        // Конструктор
        public ShapeContainer()
        {
            shapes = new List<Shape>();
        }

        /// <summary>
        /// Додавання фігури
        /// </summary>
        public void AddShape(Shape shape)
        {
            if (shape == null)
                throw new ArgumentNullException(nameof(shape), "Фігура не може бути null");

            shapes.Add(shape);
        }

        /// <summary>
        /// Видалення фігури за індексом
        /// </summary>
        public void RemoveShapeAt(int index)
        {
            if (index < 0 || index >= shapes.Count)
                throw new ArgumentOutOfRangeException(nameof(index), "Невірний індекс");

            shapes.RemoveAt(index);
        }

        /// <summary>
        /// Очищення контейнера
        /// </summary>
        public void Clear()
        {
            shapes.Clear();
        }

        /// <summary>
        /// Отримання фігури за індексом
        /// </summary>
        public Shape GetShape(int index)
        {
            if (index < 0 || index >= shapes.Count)
                throw new ArgumentOutOfRangeException(nameof(index), "Невірний індекс");

            return shapes[index];
        }

        /// <summary>
        /// Кількість фігур
        /// </summary>
        public int Count
        {
            get { return shapes.Count; }
        }

        /// <summary>
        /// Отримання всіх фігур
        /// </summary>
        public List<Shape> GetAllShapes()
        {
            return new List<Shape>(shapes); // Повертаємо копію
        }

        /// <summary>
        /// Загальна площа всіх фігур
        /// </summary>
        public double GetTotalArea()
        {
            double total = 0;
            foreach (var shape in shapes)
            {
                total += shape.CalculateArea();
            }
            return total;
        }

        /// <summary>
        /// Загальний периметр всіх фігур
        /// </summary>
        public double GetTotalPerimeter()
        {
            double total = 0;
            foreach (var shape in shapes)
            {
                total += shape.CalculatePerimeter();
            }
            return total;
        }

        /// <summary>
        /// Пошук фігури з найбільшою площею
        /// </summary>
        public Shape FindLargestByArea()
        {
            if (shapes.Count == 0)
                return null;

            Shape largest = shapes[0];
            foreach (var shape in shapes)
            {
                if (shape.CalculateArea() > largest.CalculateArea())
                    largest = shape;
            }
            return largest;
        }

        /// <summary>
        /// Пошук фігури з найменшою площею
        /// </summary>
        public Shape FindSmallestByArea()
        {
            if (shapes.Count == 0)
                return null;

            Shape smallest = shapes[0];
            foreach (var shape in shapes)
            {
                if (shape.CalculateArea() < smallest.CalculateArea())
                    smallest = shape;
            }
            return smallest;
        }

        /// <summary>
        /// Сортування за площею (зростання)
        /// </summary>
        public void SortByArea()
        {
            shapes.Sort((s1, s2) => s1.CalculateArea().CompareTo(s2.CalculateArea()));
        }

        /// <summary>
        /// Сортування за периметром (зростання)
        /// </summary>
        public void SortByPerimeter()
        {
            shapes.Sort((s1, s2) => s1.CalculatePerimeter().CompareTo(s2.CalculatePerimeter()));
        }

        /// <summary>
        /// Отримання кількості фігур кожного типу
        /// </summary>
        public Dictionary<string, int> GetShapeTypeCounts()
        {
            var counts = new Dictionary<string, int>();

            foreach (var shape in shapes)
            {
                string type = shape.GetShapeType();
                if (counts.ContainsKey(type))
                    counts[type]++;
                else
                    counts[type] = 1;
            }

            return counts;
        }

        /// <summary>
        /// Статистична інформація
        /// </summary>
        public string GetStatistics()
        {
            if (shapes.Count == 0)
                return "Контейнер порожній";

            var typeCounts = GetShapeTypeCounts();
            string stats = $"Загальна кількість фігур: {shapes.Count}\n";

            foreach (var pair in typeCounts)
            {
                stats += $"{pair.Key}: {pair.Value}\n";
            }

            stats += $"\nЗагальна площа: {GetTotalArea():F2}\n";
            stats += $"Загальний периметр: {GetTotalPerimeter():F2}\n";

            var largest = FindLargestByArea();
            var smallest = FindSmallestByArea();

            if (largest != null)
                stats += $"\nНайбільша фігура: {largest.GetShapeType()} (площа {largest.CalculateArea():F2})";

            if (smallest != null)
                stats += $"\nНайменша фігура: {smallest.GetShapeType()} (площа {smallest.CalculateArea():F2})";

            return stats;
        }
    }
}