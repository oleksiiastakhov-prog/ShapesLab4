using System;
using System.Drawing;
using System.Windows.Forms;
using ShapesLibrary;
using ShapesLibrary.Abstract;
using ShapesLibrary.Shapes;

namespace ShapesFormsApp
{
    public partial class Form1 : Form
    {
        // Контейнер для фігур
        private ShapeContainer container;

        public Form1()
        {
            InitializeComponent();
            container = new ShapeContainer();
            UpdateShapesList();
            UpdateStatistics();
        }

        /// <summary>
        /// Додавання кола
        /// </summary>
        private void btnAddCircle_Click(object sender, EventArgs e)
        {
            try
            {
                double x = Convert.ToDouble(txtX.Text);
                double y = Convert.ToDouble(txtY.Text);
                double radius = Convert.ToDouble(txtRadius.Text);

                Circle circle = new Circle(x, y, radius);
                container.AddShape(circle);

                UpdateShapesList();
                UpdateStatistics();
                DrawShapes(); // Малюємо фігури
                ClearInputs();

                MessageBox.Show("Коло успішно додано!", "Успіх", MessageBoxButtons.OK, MessageBoxIcon.Information);
            }
            catch (Exception ex)
            {
                MessageBox.Show($"Помилка: {ex.Message}", "Помилка", MessageBoxButtons.OK, MessageBoxIcon.Error);
            }
        }

        /// <summary>
        /// Додавання прямокутника
        /// </summary>
        private void btnAddRectangle_Click(object sender, EventArgs e)
        {
            try
            {
                double x = Convert.ToDouble(txtX.Text);
                double y = Convert.ToDouble(txtY.Text);
                double width = Convert.ToDouble(txtWidth.Text);
                double height = Convert.ToDouble(txtHeight.Text);

                ShapesLibrary.Shapes.Rectangle rectangle = new ShapesLibrary.Shapes.Rectangle(x, y, width, height);
                container.AddShape(rectangle);

                UpdateShapesList();
                UpdateStatistics();
                DrawShapes(); // Малюємо фігури
                ClearInputs();

                MessageBox.Show("Прямокутник успішно додано!", "Успіх", MessageBoxButtons.OK, MessageBoxIcon.Information);
            }
            catch (Exception ex)
            {
                MessageBox.Show($"Помилка: {ex.Message}", "Помилка", MessageBoxButtons.OK, MessageBoxIcon.Error);
            }
        }

        /// <summary>
        /// Додавання паралелограма
        /// </summary>
        private void btnAddParallelogram_Click(object sender, EventArgs e)
        {
            try
            {
                double x = Convert.ToDouble(txtX.Text);
                double y = Convert.ToDouble(txtY.Text);
                double baseLength = Convert.ToDouble(txtBase.Text);
                double side = Convert.ToDouble(txtSide.Text);
                double height = Convert.ToDouble(txtParHeight.Text);

                Parallelogram parallelogram = new Parallelogram(x, y, baseLength, side, height);
                container.AddShape(parallelogram);

                UpdateShapesList();
                UpdateStatistics();
                DrawShapes(); // Малюємо фігури
                ClearInputs();

                MessageBox.Show("Паралелограм успішно додано!", "Успіх", MessageBoxButtons.OK, MessageBoxIcon.Information);
            }
            catch (Exception ex)
            {
                MessageBox.Show($"Помилка: {ex.Message}", "Помилка", MessageBoxButtons.OK, MessageBoxIcon.Error);
            }
        }

        /// <summary>
        /// Видалення вибраної фігури
        /// </summary>
        private void btnDelete_Click(object sender, EventArgs e)
        {
            if (listBoxShapes.SelectedIndex == -1)
            {
                MessageBox.Show("Виберіть фігуру для видалення!", "Попередження", MessageBoxButtons.OK, MessageBoxIcon.Warning);
                return;
            }

            try
            {
                int index = listBoxShapes.SelectedIndex;
                container.RemoveShapeAt(index);

                UpdateShapesList();
                UpdateStatistics();
                DrawShapes(); // Перемалювати фігури

                MessageBox.Show("Фігуру видалено!", "Успіх", MessageBoxButtons.OK, MessageBoxIcon.Information);
            }
            catch (Exception ex)
            {
                MessageBox.Show($"Помилка: {ex.Message}", "Помилка", MessageBoxButtons.OK, MessageBoxIcon.Error);
            }
        }

        /// <summary>
        /// Очищення всього контейнера
        /// </summary>
        private void btnClear_Click(object sender, EventArgs e)
        {
            if (container.Count == 0)
            {
                MessageBox.Show("Контейнер вже порожній!", "Інформація", MessageBoxButtons.OK, MessageBoxIcon.Information);
                return;
            }

            var result = MessageBox.Show("Ви впевнені, що хочете видалити всі фігури?", "Підтвердження",
                MessageBoxButtons.YesNo, MessageBoxIcon.Question);

            if (result == DialogResult.Yes)
            {
                container.Clear();
                UpdateShapesList();
                UpdateStatistics();
                DrawShapes(); // Очистити полотно
                MessageBox.Show("Всі фігури видалено!", "Успіх", MessageBoxButtons.OK, MessageBoxIcon.Information);
            }
        }

        /// <summary>
        /// Показати детальну інформацію про вибрану фігуру
        /// </summary>
        private void btnShowInfo_Click(object sender, EventArgs e)
        {
            if (listBoxShapes.SelectedIndex == -1)
            {
                MessageBox.Show("Виберіть фігуру для перегляду інформації!", "Попередження", MessageBoxButtons.OK, MessageBoxIcon.Warning);
                return;
            }

            try
            {
                int index = listBoxShapes.SelectedIndex;
                Shape shape = container.GetShape(index);
                string info = shape.GetDetailedInfo();

                MessageBox.Show(info, "Інформація про фігуру", MessageBoxButtons.OK, MessageBoxIcon.Information);
            }
            catch (Exception ex)
            {
                MessageBox.Show($"Помилка: {ex.Message}", "Помилка", MessageBoxButtons.OK, MessageBoxIcon.Error);
            }
        }

        /// <summary>
        /// Сортування за площею
        /// </summary>
        private void btnSortByArea_Click(object sender, EventArgs e)
        {
            if (container.Count == 0)
            {
                MessageBox.Show("Контейнер порожній!", "Інформація", MessageBoxButtons.OK, MessageBoxIcon.Information);
                return;
            }

            container.SortByArea();
            UpdateShapesList();
            MessageBox.Show("Фігури відсортовано за площею!", "Успіх", MessageBoxButtons.OK, MessageBoxIcon.Information);
        }

        /// <summary>
        /// Сортування за периметром
        /// </summary>
        private void btnSortByPerimeter_Click(object sender, EventArgs e)
        {
            if (container.Count == 0)
            {
                MessageBox.Show("Контейнер порожній!", "Інформація", MessageBoxButtons.OK, MessageBoxIcon.Information);
                return;
            }

            container.SortByPerimeter();
            UpdateShapesList();
            MessageBox.Show("Фігури відсортовано за периметром!", "Успіх", MessageBoxButtons.OK, MessageBoxIcon.Information);
        }

        /// <summary>
        /// Оновлення списку фігур
        /// </summary>
        private void UpdateShapesList()
        {
            listBoxShapes.Items.Clear();

            var shapes = container.GetAllShapes();
            foreach (var shape in shapes)
            {
                listBoxShapes.Items.Add(shape.ToString());
            }

            lblCount.Text = $"Кількість фігур: {container.Count}";
        }

        /// <summary>
        /// Оновлення статистики
        /// </summary>
        private void UpdateStatistics()
        {
            txtStatistics.Text = container.GetStatistics();
        }

        /// <summary>
        /// Очищення полів введення
        /// </summary>
        private void ClearInputs()
        {
            txtX.Clear();
            txtY.Clear();
            txtRadius.Clear();
            txtWidth.Clear();
            txtHeight.Clear();
            txtBase.Clear();
            txtSide.Clear();
            txtParHeight.Clear();

            // Встановлюємо значення за замовчуванням
            txtX.Text = "0";
            txtY.Text = "0";
            txtRadius.Text = "10";
            txtWidth.Text = "20";
            txtHeight.Text = "15";
            txtBase.Text = "18";
            txtSide.Text = "12";
            txtParHeight.Text = "10";
        }

        /// <summary>
        /// Малювання всіх фігур на PictureBox
        /// </summary>
        private void DrawShapes()
        {
            // Створюємо нове зображення
            Bitmap bitmap = new Bitmap(pictureBoxCanvas.Width, pictureBoxCanvas.Height);
            Graphics g = Graphics.FromImage(bitmap);

            // Білий фон
            g.Clear(Color.White);

            // Антиаліасинг для гладких ліній
            g.SmoothingMode = System.Drawing.Drawing2D.SmoothingMode.AntiAlias;

            // Малюємо сітку
            DrawGrid(g);

            // Малюємо всі фігури
            var shapes = container.GetAllShapes();
            for (int i = 0; i < shapes.Count; i++)
            {
                DrawShape(g, shapes[i], i);
            }

            // Відображаємо зображення
            pictureBoxCanvas.Image = bitmap;
        }

        /// <summary>
        /// Малювання сітки на полотні
        /// </summary>
        private void DrawGrid(Graphics g)
        {
            Pen gridPen = new Pen(Color.LightGray, 1);
            int gridSize = 20;

            // Вертикальні лінії
            for (int x = 0; x < pictureBoxCanvas.Width; x += gridSize)
            {
                g.DrawLine(gridPen, x, 0, x, pictureBoxCanvas.Height);
            }

            // Горизонтальні лінії
            for (int y = 0; y < pictureBoxCanvas.Height; y += gridSize)
            {
                g.DrawLine(gridPen, 0, y, pictureBoxCanvas.Width, y);
            }

            gridPen.Dispose();
        }

        /// <summary>
        /// Малювання однієї фігури
        /// </summary>
        private void DrawShape(Graphics g, Shape shape, int index)
        {
            // Визначаємо колір в залежності від типу фігури
            Color color;
            Brush brush;
            Pen pen;

            if (shape is Circle)
            {
                color = Color.FromArgb(100, 255, 100, 100); // Червоний напівпрозорий
                brush = new SolidBrush(color);
                pen = new Pen(Color.Red, 2);
            }
            else if (shape is ShapesLibrary.Shapes.Rectangle)
            {
                color = Color.FromArgb(100, 100, 100, 255); // Синій напівпрозорий
                brush = new SolidBrush(color);
                pen = new Pen(Color.Blue, 2);
            }
            else if (shape is Parallelogram)
            {
                color = Color.FromArgb(100, 100, 255, 100); // Зелений напівпрозорий
                brush = new SolidBrush(color);
                pen = new Pen(Color.Green, 2);
            }
            else
            {
                color = Color.FromArgb(100, 200, 200, 200); // Сірий
                brush = new SolidBrush(color);
                pen = new Pen(Color.Gray, 2);
            }

            // Малюємо фігуру
            if (shape is Circle)
            {
                Circle circle = (Circle)shape;
                float x = (float)circle.X;
                float y = (float)circle.Y;
                float radius = (float)circle.Radius;

                // Малюємо коло
                g.FillEllipse(brush, x - radius, y - radius, radius * 2, radius * 2);
                g.DrawEllipse(pen, x - radius, y - radius, radius * 2, radius * 2);

                // Малюємо центр
                g.FillEllipse(Brushes.Black, x - 2, y - 2, 4, 4);
            }
            else if (shape is ShapesLibrary.Shapes.Rectangle)
            {
                ShapesLibrary.Shapes.Rectangle rect = (ShapesLibrary.Shapes.Rectangle)shape;
                float x = (float)rect.X;
                float y = (float)rect.Y;
                float width = (float)rect.Width;
                float height = (float)rect.Height;

                // Малюємо прямокутник
                g.FillRectangle(brush, x, y, width, height);
                g.DrawRectangle(pen, x, y, width, height);
            }
            else if (shape is Parallelogram)
            {
                Parallelogram para = (Parallelogram)shape;
                float x = (float)para.X;
                float y = (float)para.Y;
                float baseLen = (float)para.Base;
                float side = (float)para.Side;
                float height = (float)para.Height;

                // Обчислюємо зсув для паралелограма
                double angle = Math.Asin(height / side);
                float offset = (float)(side * Math.Cos(angle));

                // Точки паралелограма
                PointF[] points = new PointF[4];
                points[0] = new PointF(x, y);                    // Ліва нижня
                points[1] = new PointF(x + offset, y - height);  // Ліва верхня
                points[2] = new PointF(x + offset + baseLen, y - height); // Права верхня
                points[3] = new PointF(x + baseLen, y);          // Права нижня

                // Малюємо паралелограм
                g.FillPolygon(brush, points);
                g.DrawPolygon(pen, points);
            }

            // Підписуємо номер фігури
            string label = $"{index + 1}";
            Font font = new Font("Arial", 10, FontStyle.Bold);
            SizeF labelSize = g.MeasureString(label, font);
            g.DrawString(label, font, Brushes.Black,
                (float)shape.X - labelSize.Width / 2,
                (float)shape.Y - labelSize.Height / 2);

            brush.Dispose();
            pen.Dispose();
            font.Dispose();
        }

        /// <summary>
        /// Обробник події Paint для PictureBox
        /// </summary>
        private void pictureBoxCanvas_Paint(object sender, PaintEventArgs e)
        {
            // Малювання відбувається через DrawShapes()
        }

        /// <summary>
        /// Виділення вибраної фігури
        /// </summary>
        private void listBoxShapes_SelectedIndexChanged(object sender, EventArgs e)
        {
            DrawShapes(); // Перемалювати з виділенням
        }
    }
}