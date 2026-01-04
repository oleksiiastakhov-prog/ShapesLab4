namespace ShapesFormsApp
{
    partial class Form1
    {
        private System.ComponentModel.IContainer components = null;

        protected override void Dispose(bool disposing)
        {
            if (disposing && (components != null))
            {
                components.Dispose();
            }
            base.Dispose(disposing);
        }

        #region Windows Form Designer generated code

        private void InitializeComponent()
        {
            this.groupBoxCircle = new System.Windows.Forms.GroupBox();
            this.btnAddCircle = new System.Windows.Forms.Button();
            this.txtRadius = new System.Windows.Forms.TextBox();
            this.label3 = new System.Windows.Forms.Label();

            this.groupBoxRectangle = new System.Windows.Forms.GroupBox();
            this.btnAddRectangle = new System.Windows.Forms.Button();
            this.txtHeight = new System.Windows.Forms.TextBox();
            this.txtWidth = new System.Windows.Forms.TextBox();
            this.label5 = new System.Windows.Forms.Label();
            this.label4 = new System.Windows.Forms.Label();

            this.groupBoxParallelogram = new System.Windows.Forms.GroupBox();
            this.btnAddParallelogram = new System.Windows.Forms.Button();
            this.txtParHeight = new System.Windows.Forms.TextBox();
            this.txtSide = new System.Windows.Forms.TextBox();
            this.txtBase = new System.Windows.Forms.TextBox();
            this.label8 = new System.Windows.Forms.Label();
            this.label7 = new System.Windows.Forms.Label();
            this.label6 = new System.Windows.Forms.Label();

            this.groupBoxCoordinates = new System.Windows.Forms.GroupBox();
            this.txtY = new System.Windows.Forms.TextBox();
            this.txtX = new System.Windows.Forms.TextBox();
            this.label2 = new System.Windows.Forms.Label();
            this.label1 = new System.Windows.Forms.Label();

            this.groupBoxShapes = new System.Windows.Forms.GroupBox();
            this.lblCount = new System.Windows.Forms.Label();
            this.listBoxShapes = new System.Windows.Forms.ListBox();

            this.groupBoxActions = new System.Windows.Forms.GroupBox();
            this.btnSortByPerimeter = new System.Windows.Forms.Button();
            this.btnSortByArea = new System.Windows.Forms.Button();
            this.btnShowInfo = new System.Windows.Forms.Button();
            this.btnClear = new System.Windows.Forms.Button();
            this.btnDelete = new System.Windows.Forms.Button();

            this.groupBoxStatistics = new System.Windows.Forms.GroupBox();
            this.txtStatistics = new System.Windows.Forms.TextBox();

            this.groupBoxCanvas = new System.Windows.Forms.GroupBox();
            this.pictureBoxCanvas = new System.Windows.Forms.PictureBox();

            this.groupBoxCircle.SuspendLayout();
            this.groupBoxRectangle.SuspendLayout();
            this.groupBoxParallelogram.SuspendLayout();
            this.groupBoxCoordinates.SuspendLayout();
            this.groupBoxShapes.SuspendLayout();
            this.groupBoxActions.SuspendLayout();
            this.groupBoxStatistics.SuspendLayout();
            this.groupBoxCanvas.SuspendLayout();
            ((System.ComponentModel.ISupportInitialize)(this.pictureBoxCanvas)).BeginInit();
            this.SuspendLayout();

            // groupBoxCoordinates
            this.groupBoxCoordinates.Controls.Add(this.txtY);
            this.groupBoxCoordinates.Controls.Add(this.txtX);
            this.groupBoxCoordinates.Controls.Add(this.label2);
            this.groupBoxCoordinates.Controls.Add(this.label1);
            this.groupBoxCoordinates.Location = new System.Drawing.Point(12, 12);
            this.groupBoxCoordinates.Name = "groupBoxCoordinates";
            this.groupBoxCoordinates.Size = new System.Drawing.Size(200, 90);
            this.groupBoxCoordinates.TabIndex = 0;
            this.groupBoxCoordinates.TabStop = false;
            this.groupBoxCoordinates.Text = "Координати (X, Y на полотні)";

            // label1
            this.label1.AutoSize = true;
            this.label1.Location = new System.Drawing.Point(15, 30);
            this.label1.Name = "label1";
            this.label1.Size = new System.Drawing.Size(17, 13);
            this.label1.TabIndex = 0;
            this.label1.Text = "X:";

            // txtX
            this.txtX.Location = new System.Drawing.Point(50, 27);
            this.txtX.Name = "txtX";
            this.txtX.Size = new System.Drawing.Size(130, 20);
            this.txtX.TabIndex = 1;
            this.txtX.Text = "100";

            // label2
            this.label2.AutoSize = true;
            this.label2.Location = new System.Drawing.Point(15, 56);
            this.label2.Name = "label2";
            this.label2.Size = new System.Drawing.Size(17, 13);
            this.label2.TabIndex = 2;
            this.label2.Text = "Y:";

            // txtY
            this.txtY.Location = new System.Drawing.Point(50, 53);
            this.txtY.Name = "txtY";
            this.txtY.Size = new System.Drawing.Size(130, 20);
            this.txtY.TabIndex = 3;
            this.txtY.Text = "100";

            // groupBoxCircle
            this.groupBoxCircle.Controls.Add(this.btnAddCircle);
            this.groupBoxCircle.Controls.Add(this.txtRadius);
            this.groupBoxCircle.Controls.Add(this.label3);
            this.groupBoxCircle.Location = new System.Drawing.Point(12, 108);
            this.groupBoxCircle.Name = "groupBoxCircle";
            this.groupBoxCircle.Size = new System.Drawing.Size(200, 90);
            this.groupBoxCircle.TabIndex = 1;
            this.groupBoxCircle.TabStop = false;
            this.groupBoxCircle.Text = "Коло";

            // label3
            this.label3.AutoSize = true;
            this.label3.Location = new System.Drawing.Point(15, 30);
            this.label3.Name = "label3";
            this.label3.Size = new System.Drawing.Size(47, 13);
            this.label3.TabIndex = 0;
            this.label3.Text = "Радіус:";

            // txtRadius
            this.txtRadius.Location = new System.Drawing.Point(70, 27);
            this.txtRadius.Name = "txtRadius";
            this.txtRadius.Size = new System.Drawing.Size(110, 20);
            this.txtRadius.TabIndex = 1;
            this.txtRadius.Text = "30";

            // btnAddCircle
            this.btnAddCircle.Location = new System.Drawing.Point(18, 55);
            this.btnAddCircle.Name = "btnAddCircle";
            this.btnAddCircle.Size = new System.Drawing.Size(162, 23);
            this.btnAddCircle.TabIndex = 2;
            this.btnAddCircle.Text = "Додати коло";
            this.btnAddCircle.UseVisualStyleBackColor = true;
            this.btnAddCircle.Click += new System.EventHandler(this.btnAddCircle_Click);

            // groupBoxRectangle
            this.groupBoxRectangle.Controls.Add(this.btnAddRectangle);
            this.groupBoxRectangle.Controls.Add(this.txtHeight);
            this.groupBoxRectangle.Controls.Add(this.txtWidth);
            this.groupBoxRectangle.Controls.Add(this.label5);
            this.groupBoxRectangle.Controls.Add(this.label4);
            this.groupBoxRectangle.Location = new System.Drawing.Point(12, 204);
            this.groupBoxRectangle.Name = "groupBoxRectangle";
            this.groupBoxRectangle.Size = new System.Drawing.Size(200, 115);
            this.groupBoxRectangle.TabIndex = 2;
            this.groupBoxRectangle.TabStop = false;
            this.groupBoxRectangle.Text = "Прямокутник";

            // label4
            this.label4.AutoSize = true;
            this.label4.Location = new System.Drawing.Point(15, 30);
            this.label4.Name = "label4";
            this.label4.Size = new System.Drawing.Size(51, 13);
            this.label4.TabIndex = 0;
            this.label4.Text = "Ширина:";

            // txtWidth
            this.txtWidth.Location = new System.Drawing.Point(70, 27);
            this.txtWidth.Name = "txtWidth";
            this.txtWidth.Size = new System.Drawing.Size(110, 20);
            this.txtWidth.TabIndex = 1;
            this.txtWidth.Text = "60";

            // label5
            this.label5.AutoSize = true;
            this.label5.Location = new System.Drawing.Point(15, 56);
            this.label5.Name = "label5";
            this.label5.Size = new System.Drawing.Size(48, 13);
            this.label5.TabIndex = 2;
            this.label5.Text = "Висота:";

            // txtHeight
            this.txtHeight.Location = new System.Drawing.Point(70, 53);
            this.txtHeight.Name = "txtHeight";
            this.txtHeight.Size = new System.Drawing.Size(110, 20);
            this.txtHeight.TabIndex = 3;
            this.txtHeight.Text = "40";

            // btnAddRectangle
            this.btnAddRectangle.Location = new System.Drawing.Point(18, 82);
            this.btnAddRectangle.Name = "btnAddRectangle";
            this.btnAddRectangle.Size = new System.Drawing.Size(162, 23);
            this.btnAddRectangle.TabIndex = 4;
            this.btnAddRectangle.Text = "Додати прямокутник";
            this.btnAddRectangle.UseVisualStyleBackColor = true;
            this.btnAddRectangle.Click += new System.EventHandler(this.btnAddRectangle_Click);

            // groupBoxParallelogram
            this.groupBoxParallelogram.Controls.Add(this.btnAddParallelogram);
            this.groupBoxParallelogram.Controls.Add(this.txtParHeight);
            this.groupBoxParallelogram.Controls.Add(this.txtSide);
            this.groupBoxParallelogram.Controls.Add(this.txtBase);
            this.groupBoxParallelogram.Controls.Add(this.label8);
            this.groupBoxParallelogram.Controls.Add(this.label7);
            this.groupBoxParallelogram.Controls.Add(this.label6);
            this.groupBoxParallelogram.Location = new System.Drawing.Point(12, 325);
            this.groupBoxParallelogram.Name = "groupBoxParallelogram";
            this.groupBoxParallelogram.Size = new System.Drawing.Size(200, 145);
            this.groupBoxParallelogram.TabIndex = 3;
            this.groupBoxParallelogram.TabStop = false;
            this.groupBoxParallelogram.Text = "Паралелограм";

            // label6
            this.label6.AutoSize = true;
            this.label6.Location = new System.Drawing.Point(15, 30);
            this.label6.Name = "label6";
            this.label6.Size = new System.Drawing.Size(49, 13);
            this.label6.TabIndex = 0;
            this.label6.Text = "Основа:";

            // txtBase
            this.txtBase.Location = new System.Drawing.Point(70, 27);
            this.txtBase.Name = "txtBase";
            this.txtBase.Size = new System.Drawing.Size(110, 20);
            this.txtBase.TabIndex = 1;
            this.txtBase.Text = "70";

            // label7
            this.label7.AutoSize = true;
            this.label7.Location = new System.Drawing.Point(15, 56);
            this.label7.Name = "label7";
            this.label7.Size = new System.Drawing.Size(51, 13);
            this.label7.TabIndex = 2;
            this.label7.Text = "Сторона:";

            // txtSide
            this.txtSide.Location = new System.Drawing.Point(70, 53);
            this.txtSide.Name = "txtSide";
            this.txtSide.Size = new System.Drawing.Size(110, 20);
            this.txtSide.TabIndex = 3;
            this.txtSide.Text = "50";

            // label8
            this.label8.AutoSize = true;
            this.label8.Location = new System.Drawing.Point(15, 82);
            this.label8.Name = "label8";
            this.label8.Size = new System.Drawing.Size(48, 13);
            this.label8.TabIndex = 4;
            this.label8.Text = "Висота:";

            // txtParHeight
            this.txtParHeight.Location = new System.Drawing.Point(70, 79);
            this.txtParHeight.Name = "txtParHeight";
            this.txtParHeight.Size = new System.Drawing.Size(110, 20);
            this.txtParHeight.TabIndex = 5;
            this.txtParHeight.Text = "40";

            // btnAddParallelogram
            this.btnAddParallelogram.Location = new System.Drawing.Point(18, 108);
            this.btnAddParallelogram.Name = "btnAddParallelogram";
            this.btnAddParallelogram.Size = new System.Drawing.Size(162, 23);
            this.btnAddParallelogram.TabIndex = 6;
            this.btnAddParallelogram.Text = "Додати паралелограм";
            this.btnAddParallelogram.UseVisualStyleBackColor = true;
            this.btnAddParallelogram.Click += new System.EventHandler(this.btnAddParallelogram_Click);

            // groupBoxShapes
            this.groupBoxShapes.Controls.Add(this.lblCount);
            this.groupBoxShapes.Controls.Add(this.listBoxShapes);
            this.groupBoxShapes.Location = new System.Drawing.Point(640, 12);
            this.groupBoxShapes.Name = "groupBoxShapes";
            this.groupBoxShapes.Size = new System.Drawing.Size(340, 250);
            this.groupBoxShapes.TabIndex = 4;
            this.groupBoxShapes.TabStop = false;
            this.groupBoxShapes.Text = "Список фігур";

            // listBoxShapes
            this.listBoxShapes.FormattingEnabled = true;
            this.listBoxShapes.Location = new System.Drawing.Point(15, 25);
            this.listBoxShapes.Name = "listBoxShapes";
            this.listBoxShapes.Size = new System.Drawing.Size(310, 186);
            this.listBoxShapes.TabIndex = 0;
            this.listBoxShapes.SelectedIndexChanged += new System.EventHandler(this.listBoxShapes_SelectedIndexChanged);

            // lblCount
            this.lblCount.AutoSize = true;
            this.lblCount.Font = new System.Drawing.Font("Microsoft Sans Serif", 9F, System.Drawing.FontStyle.Bold);
            this.lblCount.Location = new System.Drawing.Point(15, 220);
            this.lblCount.Name = "lblCount";
            this.lblCount.Size = new System.Drawing.Size(125, 15);
            this.lblCount.TabIndex = 1;
            this.lblCount.Text = "Кількість фігур: 0";

            // groupBoxActions
            this.groupBoxActions.Controls.Add(this.btnSortByPerimeter);
            this.groupBoxActions.Controls.Add(this.btnSortByArea);
            this.groupBoxActions.Controls.Add(this.btnShowInfo);
            this.groupBoxActions.Controls.Add(this.btnClear);
            this.groupBoxActions.Controls.Add(this.btnDelete);
            this.groupBoxActions.Location = new System.Drawing.Point(640, 268);
            this.groupBoxActions.Name = "groupBoxActions";
            this.groupBoxActions.Size = new System.Drawing.Size(340, 90);
            this.groupBoxActions.TabIndex = 5;
            this.groupBoxActions.TabStop = false;
            this.groupBoxActions.Text = "Дії";

            // btnDelete
            this.btnDelete.Location = new System.Drawing.Point(15, 25);
            this.btnDelete.Name = "btnDelete";
            this.btnDelete.Size = new System.Drawing.Size(100, 25);
            this.btnDelete.TabIndex = 0;
            this.btnDelete.Text = "Видалити";
            this.btnDelete.UseVisualStyleBackColor = true;
            this.btnDelete.Click += new System.EventHandler(this.btnDelete_Click);

            // btnClear
            this.btnClear.Location = new System.Drawing.Point(121, 25);
            this.btnClear.Name = "btnClear";
            this.btnClear.Size = new System.Drawing.Size(100, 25);
            this.btnClear.TabIndex = 1;
            this.btnClear.Text = "Очистити все";
            this.btnClear.UseVisualStyleBackColor = true;
            this.btnClear.Click += new System.EventHandler(this.btnClear_Click);

            // btnShowInfo
            this.btnShowInfo.Location = new System.Drawing.Point(227, 25);
            this.btnShowInfo.Name = "btnShowInfo";
            this.btnShowInfo.Size = new System.Drawing.Size(98, 25);
            this.btnShowInfo.TabIndex = 2;
            this.btnShowInfo.Text = "Інфо";
            this.btnShowInfo.UseVisualStyleBackColor = true;
            this.btnShowInfo.Click += new System.EventHandler(this.btnShowInfo_Click);

            // btnSortByArea
            this.btnSortByArea.Location = new System.Drawing.Point(15, 56);
            this.btnSortByArea.Name = "btnSortByArea";
            this.btnSortByArea.Size = new System.Drawing.Size(153, 25);
            this.btnSortByArea.TabIndex = 3;
            this.btnSortByArea.Text = "Сортувати за площею";
            this.btnSortByArea.UseVisualStyleBackColor = true;
            this.btnSortByArea.Click += new System.EventHandler(this.btnSortByArea_Click);

            // btnSortByPerimeter
            this.btnSortByPerimeter.Location = new System.Drawing.Point(174, 56);
            this.btnSortByPerimeter.Name = "btnSortByPerimeter";
            this.btnSortByPerimeter.Size = new System.Drawing.Size(151, 25);
            this.btnSortByPerimeter.TabIndex = 4;
            this.btnSortByPerimeter.Text = "Сортувати за периметром";
            this.btnSortByPerimeter.UseVisualStyleBackColor = true;
            this.btnSortByPerimeter.Click += new System.EventHandler(this.btnSortByPerimeter_Click);

            // groupBoxStatistics
            this.groupBoxStatistics.Controls.Add(this.txtStatistics);
            this.groupBoxStatistics.Location = new System.Drawing.Point(640, 364);
            this.groupBoxStatistics.Name = "groupBoxStatistics";
            this.groupBoxStatistics.Size = new System.Drawing.Size(340, 106);
            this.groupBoxStatistics.TabIndex = 6;
            this.groupBoxStatistics.TabStop = false;
            this.groupBoxStatistics.Text = "Статистика";

            // txtStatistics
            this.txtStatistics.Location = new System.Drawing.Point(15, 25);
            this.txtStatistics.Multiline = true;
            this.txtStatistics.Name = "txtStatistics";
            this.txtStatistics.ReadOnly = true;
            this.txtStatistics.ScrollBars = System.Windows.Forms.ScrollBars.Vertical;
            this.txtStatistics.Size = new System.Drawing.Size(310, 70);
            this.txtStatistics.TabIndex = 0;

            // groupBoxCanvas
            this.groupBoxCanvas.Controls.Add(this.pictureBoxCanvas);
            this.groupBoxCanvas.Location = new System.Drawing.Point(230, 12);
            this.groupBoxCanvas.Name = "groupBoxCanvas";
            this.groupBoxCanvas.Size = new System.Drawing.Size(400, 458);
            this.groupBoxCanvas.TabIndex = 7;
            this.groupBoxCanvas.TabStop = false;
            this.groupBoxCanvas.Text = "Графічне відображення";

            // pictureBoxCanvas
            this.pictureBoxCanvas.BackColor = System.Drawing.Color.White;
            this.pictureBoxCanvas.BorderStyle = System.Windows.Forms.BorderStyle.FixedSingle;
            this.pictureBoxCanvas.Location = new System.Drawing.Point(15, 25);
            this.pictureBoxCanvas.Name = "pictureBoxCanvas";
            this.pictureBoxCanvas.Size = new System.Drawing.Size(370, 420);
            this.pictureBoxCanvas.TabIndex = 0;
            this.pictureBoxCanvas.TabStop = false;
            this.pictureBoxCanvas.Paint += new System.Windows.Forms.PaintEventHandler(this.pictureBoxCanvas_Paint);

            // Form1
            this.AutoScaleDimensions = new System.Drawing.SizeF(6F, 13F);
            this.AutoScaleMode = System.Windows.Forms.AutoScaleMode.Font;
            this.ClientSize = new System.Drawing.Size(992, 482);
            this.Controls.Add(this.groupBoxCanvas);
            this.Controls.Add(this.groupBoxStatistics);
            this.Controls.Add(this.groupBoxActions);
            this.Controls.Add(this.groupBoxShapes);
            this.Controls.Add(this.groupBoxParallelogram);
            this.Controls.Add(this.groupBoxRectangle);
            this.Controls.Add(this.groupBoxCircle);
            this.Controls.Add(this.groupBoxCoordinates);
            this.FormBorderStyle = System.Windows.Forms.FormBorderStyle.FixedSingle;
            this.MaximizeBox = false;
            this.Name = "Form1";
            this.StartPosition = System.Windows.Forms.FormStartPosition.CenterScreen;
            this.Text = "Фігури на площині - ЛР4 | Астахов Олексій ІТШІ-24-1";
            this.groupBoxCircle.ResumeLayout(false);
            this.groupBoxCircle.PerformLayout();
            this.groupBoxRectangle.ResumeLayout(false);
            this.groupBoxRectangle.PerformLayout();
            this.groupBoxParallelogram.ResumeLayout(false);
            this.groupBoxParallelogram.PerformLayout();
            this.groupBoxCoordinates.ResumeLayout(false);
            this.groupBoxCoordinates.PerformLayout();
            this.groupBoxShapes.ResumeLayout(false);
            this.groupBoxShapes.PerformLayout();
            this.groupBoxActions.ResumeLayout(false);
            this.groupBoxStatistics.ResumeLayout(false);
            this.groupBoxStatistics.PerformLayout();
            this.groupBoxCanvas.ResumeLayout(false);
            ((System.ComponentModel.ISupportInitialize)(this.pictureBoxCanvas)).EndInit();
            this.groupBoxCanvas.ResumeLayout(false);
            this.ResumeLayout(false);
        }

        #endregion

        private System.Windows.Forms.GroupBox groupBoxCircle;
        private System.Windows.Forms.Button btnAddCircle;
        private System.Windows.Forms.TextBox txtRadius;
        private System.Windows.Forms.Label label3;
        private System.Windows.Forms.GroupBox groupBoxRectangle;
        private System.Windows.Forms.Button btnAddRectangle;
        private System.Windows.Forms.TextBox txtHeight;
        private System.Windows.Forms.TextBox txtWidth;
        private System.Windows.Forms.Label label5;
        private System.Windows.Forms.Label label4;
        private System.Windows.Forms.GroupBox groupBoxParallelogram;
        private System.Windows.Forms.Button btnAddParallelogram;
        private System.Windows.Forms.TextBox txtParHeight;
        private System.Windows.Forms.TextBox txtSide;
        private System.Windows.Forms.TextBox txtBase;
        private System.Windows.Forms.Label label8;
        private System.Windows.Forms.Label label7;
        private System.Windows.Forms.Label label6;
        private System.Windows.Forms.GroupBox groupBoxCoordinates;
        private System.Windows.Forms.TextBox txtY;
        private System.Windows.Forms.TextBox txtX;
        private System.Windows.Forms.Label label2;
        private System.Windows.Forms.Label label1;
        private System.Windows.Forms.GroupBox groupBoxShapes;
        private System.Windows.Forms.Label lblCount;
        private System.Windows.Forms.ListBox listBoxShapes;
        private System.Windows.Forms.GroupBox groupBoxActions;
        private System.Windows.Forms.Button btnSortByPerimeter;
        private System.Windows.Forms.Button btnSortByArea;
        private System.Windows.Forms.Button btnShowInfo;
        private System.Windows.Forms.Button btnClear;
        private System.Windows.Forms.Button btnDelete;
        private System.Windows.Forms.GroupBox groupBoxStatistics;
        private System.Windows.Forms.TextBox txtStatistics;
        private System.Windows.Forms.GroupBox groupBoxCanvas;
        private System.Windows.Forms.PictureBox pictureBoxCanvas;
    }
}