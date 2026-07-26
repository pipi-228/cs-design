namespace SVKS
{
    partial class Form1
    {
        private System.ComponentModel.IContainer components = null;

        // Элементы управления
        private System.Windows.Forms.TabControl tabControl1;
        private System.Windows.Forms.TabPage tabPage1;
        private System.Windows.Forms.TabPage tabPage2;
        private System.Windows.Forms.TabPage tabPage3;
        private System.Windows.Forms.TabPage tabPage4;

        // Вкладка 1 - Исходные данные и матрица
        private System.Windows.Forms.GroupBox groupBoxInitialData;
        private System.Windows.Forms.DataGridView dataGridViewInitialData;
        private System.Windows.Forms.GroupBox groupBoxDiscipline;
        private System.Windows.Forms.RadioButton radioBP;
        private System.Windows.Forms.RadioButton radioOP;
        private System.Windows.Forms.RadioButton radioAP;
        private System.Windows.Forms.RadioButton radioSP;
        private System.Windows.Forms.GroupBox groupBoxB;
        private System.Windows.Forms.Label labelB;
        private System.Windows.Forms.TextBox textBoxB;
        private System.Windows.Forms.Button btnCalculateBmin;
        private System.Windows.Forms.Button btnCreateMatrix;
        private System.Windows.Forms.GroupBox groupBoxMatrix;
        private System.Windows.Forms.DataGridView dataGridViewMatrix;
        private System.Windows.Forms.Button btnApplyMatrix;
        private System.Windows.Forms.Button btnCalculate;

        // Вкладка 2 - Результаты расчетов
        private System.Windows.Forms.GroupBox groupBoxResults;
        private System.Windows.Forms.TextBox textBoxResult;
        private System.Windows.Forms.GroupBox groupBoxCalculations;
        private System.Windows.Forms.DataGridView dataGridViewCalculations;
        private System.Windows.Forms.TextBox textBoxCalculations;

        // Вкладка 3 - Глава 4
        private System.Windows.Forms.GroupBox groupBoxChapter4;
        private System.Windows.Forms.TextBox textBoxChapter4;
        private System.Windows.Forms.Button btnChapter4Calculate;

        // Вкладка 4 - Графики
        private System.Windows.Forms.GroupBox groupBoxCharts;
        private System.Windows.Forms.Button button1;
        private System.Windows.Forms.Button button2;
        private System.Windows.Forms.Button button3;

        // Вкладки 5 и 6 - для глав 5 и 6
        private System.Windows.Forms.TabPage tabPage5;
        private System.Windows.Forms.TabPage tabPage6;
        private System.Windows.Forms.GroupBox groupBoxChapter6;
        private System.Windows.Forms.TextBox textBoxChapter6;
        private System.Windows.Forms.Button btnChapter6Calculate;
        private System.Windows.Forms.GroupBox groupBoxChapter7;
        private System.Windows.Forms.TextBox textBoxChapter7;
        private System.Windows.Forms.Button btnChapter7Calculate;


        protected override void Dispose(bool disposing)
        {
            if (disposing && (components != null))
            {
                components.Dispose();
            }
            base.Dispose(disposing);
        }

        private void InitializeComponent()
        {
            this.tabControl1 = new System.Windows.Forms.TabControl();
            this.tabPage1 = new System.Windows.Forms.TabPage();
            this.tabPage2 = new System.Windows.Forms.TabPage();
            this.tabPage3 = new System.Windows.Forms.TabPage();
            this.tabPage4 = new System.Windows.Forms.TabPage();

            // Вкладка 1
            this.groupBoxInitialData = new System.Windows.Forms.GroupBox();
            this.dataGridViewInitialData = new System.Windows.Forms.DataGridView();
            this.groupBoxDiscipline = new System.Windows.Forms.GroupBox();
            this.radioBP = new System.Windows.Forms.RadioButton();
            this.radioOP = new System.Windows.Forms.RadioButton();
            this.radioAP = new System.Windows.Forms.RadioButton();
            this.radioSP = new System.Windows.Forms.RadioButton();
            this.groupBoxB = new System.Windows.Forms.GroupBox();
            this.labelB = new System.Windows.Forms.Label();
            this.textBoxB = new System.Windows.Forms.TextBox();
            this.btnCalculateBmin = new System.Windows.Forms.Button();
            this.btnCreateMatrix = new System.Windows.Forms.Button();
            this.groupBoxMatrix = new System.Windows.Forms.GroupBox();
            this.dataGridViewMatrix = new System.Windows.Forms.DataGridView();
            this.btnApplyMatrix = new System.Windows.Forms.Button();
            this.btnCalculate = new System.Windows.Forms.Button();

            // Вкладка 2
            this.groupBoxResults = new System.Windows.Forms.GroupBox();
            this.textBoxResult = new System.Windows.Forms.TextBox();
            this.groupBoxCalculations = new System.Windows.Forms.GroupBox();
            this.dataGridViewCalculations = new System.Windows.Forms.DataGridView();
            this.textBoxCalculations = new System.Windows.Forms.TextBox();

            // Вкладка 3
            this.groupBoxChapter4 = new System.Windows.Forms.GroupBox();
            this.textBoxChapter4 = new System.Windows.Forms.TextBox();
            this.btnChapter4Calculate = new System.Windows.Forms.Button();

            // Вкладка 4
            this.groupBoxCharts = new System.Windows.Forms.GroupBox();
            this.button1 = new System.Windows.Forms.Button();
            this.button2 = new System.Windows.Forms.Button();
            this.button3 = new System.Windows.Forms.Button();

            // 
            // tabControl1
            // 
            this.tabControl1.Controls.Add(this.tabPage1);
            this.tabControl1.Controls.Add(this.tabPage2);
            this.tabControl1.Controls.Add(this.tabPage3);
            this.tabControl1.Controls.Add(this.tabPage4);
            this.tabControl1.Dock = System.Windows.Forms.DockStyle.Fill;
            this.tabControl1.Location = new System.Drawing.Point(0, 0);
            this.tabControl1.Name = "tabControl1";
            this.tabControl1.SelectedIndex = 0;
            this.tabControl1.Size = new System.Drawing.Size(1200, 700);
            this.tabControl1.TabIndex = 0;

            // 
            // tabPage1
            // 
            this.tabPage1.Controls.Add(this.groupBoxInitialData);
            this.tabPage1.Controls.Add(this.groupBoxDiscipline);
            this.tabPage1.Controls.Add(this.groupBoxB);
            this.tabPage1.Controls.Add(this.btnCreateMatrix);
            this.tabPage1.Controls.Add(this.groupBoxMatrix);
            this.tabPage1.Controls.Add(this.btnApplyMatrix);
            this.tabPage1.Controls.Add(this.btnCalculate);
            this.tabPage1.Location = new System.Drawing.Point(4, 22);
            this.tabPage1.Name = "tabPage1";
            this.tabPage1.Padding = new System.Windows.Forms.Padding(3);
            this.tabPage1.Size = new System.Drawing.Size(1192, 674);
            this.tabPage1.TabIndex = 0;
            this.tabPage1.Text = "Исходные данные";
            this.tabPage1.UseVisualStyleBackColor = true;

            // 
            // groupBoxInitialData
            // 
            this.groupBoxInitialData.Controls.Add(this.dataGridViewInitialData);
            this.groupBoxInitialData.Location = new System.Drawing.Point(10, 10);
            this.groupBoxInitialData.Name = "groupBoxInitialData";
            this.groupBoxInitialData.Size = new System.Drawing.Size(450, 200);
            this.groupBoxInitialData.TabIndex = 0;
            this.groupBoxInitialData.TabStop = false;
            this.groupBoxInitialData.Text = "Исходные данные (λ, θ, ν, ω)";

            // 
            // dataGridViewInitialData
            // 
            this.dataGridViewInitialData.AllowUserToAddRows = false;
            this.dataGridViewInitialData.AllowUserToDeleteRows = false;
            this.dataGridViewInitialData.ColumnHeadersHeightSizeMode = System.Windows.Forms.DataGridViewColumnHeadersHeightSizeMode.AutoSize;
            this.dataGridViewInitialData.Dock = System.Windows.Forms.DockStyle.Fill;
            this.dataGridViewInitialData.Location = new System.Drawing.Point(3, 16);
            this.dataGridViewInitialData.Name = "dataGridViewInitialData";
            this.dataGridViewInitialData.ReadOnly = true;
            this.dataGridViewInitialData.RowHeadersVisible = false;
            this.dataGridViewInitialData.Size = new System.Drawing.Size(444, 181);
            this.dataGridViewInitialData.TabIndex = 0;

            // 
            // groupBoxDiscipline
            // 
            this.groupBoxDiscipline.Controls.Add(this.radioBP);
            this.groupBoxDiscipline.Controls.Add(this.radioOP);
            this.groupBoxDiscipline.Controls.Add(this.radioAP);
            this.groupBoxDiscipline.Controls.Add(this.radioSP);
            this.groupBoxDiscipline.Location = new System.Drawing.Point(470, 10);
            this.groupBoxDiscipline.Name = "groupBoxDiscipline";
            this.groupBoxDiscipline.Size = new System.Drawing.Size(200, 140);
            this.groupBoxDiscipline.TabIndex = 1;
            this.groupBoxDiscipline.TabStop = false;
            this.groupBoxDiscipline.Text = "Дисциплина обслуживания";

            // 
            // radioBP
            // 
            this.radioBP.AutoSize = true;
            this.radioBP.Checked = true;
            this.radioBP.Location = new System.Drawing.Point(20, 25);
            this.radioBP.Name = "radioBP";
            this.radioBP.Size = new System.Drawing.Size(97, 17);
            this.radioBP.TabIndex = 0;
            this.radioBP.TabStop = true;
            this.radioBP.Text = "Бесприоритетная";
            this.radioBP.UseVisualStyleBackColor = true;

            // 
            // radioOP
            // 
            this.radioOP.AutoSize = true;
            this.radioOP.Location = new System.Drawing.Point(20, 50);
            this.radioOP.Name = "radioOP";
            this.radioOP.Size = new System.Drawing.Size(128, 17);
            this.radioOP.TabIndex = 1;
            this.radioOP.Text = "Относительный приоритет";
            this.radioOP.UseVisualStyleBackColor = true;

            // 
            // radioAP
            // 
            this.radioAP.AutoSize = true;
            this.radioAP.Location = new System.Drawing.Point(20, 75);
            this.radioAP.Name = "radioAP";
            this.radioAP.Size = new System.Drawing.Size(135, 17);
            this.radioAP.TabIndex = 2;
            this.radioAP.Text = "Абсолютный приоритет";
            this.radioAP.UseVisualStyleBackColor = true;

            // 
            // radioSP
            // 
            this.radioSP.AutoSize = true;
            this.radioSP.Location = new System.Drawing.Point(20, 100);
            this.radioSP.Name = "radioSP";
            this.radioSP.Size = new System.Drawing.Size(135, 17);
            this.radioSP.TabIndex = 3;
            this.radioSP.Text = "Смешанный приоритет";
            this.radioSP.UseVisualStyleBackColor = true;

            // 
            // groupBoxB
            // 
            this.groupBoxB.Controls.Add(this.labelB);
            this.groupBoxB.Controls.Add(this.textBoxB);
            this.groupBoxB.Controls.Add(this.btnCalculateBmin);
            this.groupBoxB.Location = new System.Drawing.Point(470, 160);
            this.groupBoxB.Name = "groupBoxB";
            this.groupBoxB.Size = new System.Drawing.Size(200, 100);
            this.groupBoxB.TabIndex = 2;
            this.groupBoxB.TabStop = false;
            this.groupBoxB.Text = "Параметр B";

            // 
            // labelB
            // 
            this.labelB.AutoSize = true;
            this.labelB.Location = new System.Drawing.Point(20, 30);
            this.labelB.Name = "labelB";
            this.labelB.Size = new System.Drawing.Size(42, 13);
            this.labelB.TabIndex = 0;
            this.labelB.Text = "Значение B:";

            // 
            // textBoxB
            // 
            this.textBoxB.Location = new System.Drawing.Point(20, 50);
            this.textBoxB.Name = "textBoxB";
            this.textBoxB.Size = new System.Drawing.Size(160, 20);
            this.textBoxB.TabIndex = 1;
            this.textBoxB.Text = "400000";

            // 
            // btnCalculateBmin
            // 
            this.btnCalculateBmin.Location = new System.Drawing.Point(20, 75);
            this.btnCalculateBmin.Name = "btnCalculateBmin";
            this.btnCalculateBmin.Size = new System.Drawing.Size(160, 23);
            this.btnCalculateBmin.TabIndex = 2;
            this.btnCalculateBmin.Text = "Рассчитать Bmin";
            this.btnCalculateBmin.UseVisualStyleBackColor = true;
            this.btnCalculateBmin.Click += new System.EventHandler(this.btnCalculateBmin_Click);

            // 
            // btnCreateMatrix
            // 
            this.btnCreateMatrix.Location = new System.Drawing.Point(470, 270);
            this.btnCreateMatrix.Name = "btnCreateMatrix";
            this.btnCreateMatrix.Size = new System.Drawing.Size(200, 30);
            this.btnCreateMatrix.TabIndex = 3;
            this.btnCreateMatrix.Text = "Сформировать матрицу q";
            this.btnCreateMatrix.UseVisualStyleBackColor = true;
            this.btnCreateMatrix.Click += new System.EventHandler(this.btnCreateMatrix_Click);

            // 
            // groupBoxMatrix
            // 
            this.groupBoxMatrix.Controls.Add(this.dataGridViewMatrix);
            this.groupBoxMatrix.Location = new System.Drawing.Point(10, 220);
            this.groupBoxMatrix.Name = "groupBoxMatrix";
            this.groupBoxMatrix.Size = new System.Drawing.Size(450, 350);
            this.groupBoxMatrix.TabIndex = 4;
            this.groupBoxMatrix.TabStop = false;
            this.groupBoxMatrix.Text = "Матрица приоритетов q (5x5) - можно редактировать";

            // 
            // dataGridViewMatrix
            // 
            this.dataGridViewMatrix.AllowUserToAddRows = false;
            this.dataGridViewMatrix.AllowUserToDeleteRows = false;
            this.dataGridViewMatrix.ColumnHeadersHeightSizeMode = System.Windows.Forms.DataGridViewColumnHeadersHeightSizeMode.AutoSize;
            this.dataGridViewMatrix.Dock = System.Windows.Forms.DockStyle.Fill;
            this.dataGridViewMatrix.Location = new System.Drawing.Point(3, 16);
            this.dataGridViewMatrix.Name = "dataGridViewMatrix";
            this.dataGridViewMatrix.ReadOnly = false;
            this.dataGridViewMatrix.RowHeadersVisible = false;
            this.dataGridViewMatrix.Size = new System.Drawing.Size(444, 331);
            this.dataGridViewMatrix.TabIndex = 0;

            // 
            // btnApplyMatrix
            // 
            this.btnApplyMatrix.Location = new System.Drawing.Point(470, 310);
            this.btnApplyMatrix.Name = "btnApplyMatrix";
            this.btnApplyMatrix.Size = new System.Drawing.Size(200, 30);
            this.btnApplyMatrix.TabIndex = 5;
            this.btnApplyMatrix.Text = "Применить изменения матрицы";
            this.btnApplyMatrix.UseVisualStyleBackColor = true;
            this.btnApplyMatrix.Click += new System.EventHandler(this.btnApplyMatrix_Click);

            // 
            // btnCalculate
            // 
            this.btnCalculate.Location = new System.Drawing.Point(470, 350);
            this.btnCalculate.Name = "btnCalculate";
            this.btnCalculate.Size = new System.Drawing.Size(200, 30);
            this.btnCalculate.TabIndex = 6;
            this.btnCalculate.Text = "Рассчитать показатели";
            this.btnCalculate.UseVisualStyleBackColor = true;
            this.btnCalculate.Click += new System.EventHandler(this.btnCalculate_Click);

            // 
            // tabPage2
            // 
            this.tabPage2.Controls.Add(this.groupBoxResults);
            this.tabPage2.Controls.Add(this.groupBoxCalculations);
            this.tabPage2.Location = new System.Drawing.Point(4, 22);
            this.tabPage2.Name = "tabPage2";
            this.tabPage2.Padding = new System.Windows.Forms.Padding(3);
            this.tabPage2.Size = new System.Drawing.Size(1192, 674);
            this.tabPage2.TabIndex = 1;
            this.tabPage2.Text = "Результаты расчетов";
            this.tabPage2.UseVisualStyleBackColor = true;

            // 
            // groupBoxResults
            // 
            this.groupBoxResults.Controls.Add(this.textBoxResult);
            this.groupBoxResults.Location = new System.Drawing.Point(10, 10);
            this.groupBoxResults.Name = "groupBoxResults";
            this.groupBoxResults.Size = new System.Drawing.Size(1172, 150);
            this.groupBoxResults.TabIndex = 0;
            this.groupBoxResults.TabStop = false;
            this.groupBoxResults.Text = "Результаты вычислений";

            // 
            // textBoxResult
            // 
            this.textBoxResult.Dock = System.Windows.Forms.DockStyle.Fill;
            this.textBoxResult.Location = new System.Drawing.Point(3, 16);
            this.textBoxResult.Multiline = true;
            this.textBoxResult.Name = "textBoxResult";
            this.textBoxResult.ReadOnly = true;
            this.textBoxResult.ScrollBars = System.Windows.Forms.ScrollBars.Vertical;
            this.textBoxResult.Size = new System.Drawing.Size(1166, 131);
            this.textBoxResult.TabIndex = 0;

            // 
            // groupBoxCalculations
            // 
            this.groupBoxCalculations.Controls.Add(this.dataGridViewCalculations);
            this.groupBoxCalculations.Controls.Add(this.textBoxCalculations);
            this.groupBoxCalculations.Location = new System.Drawing.Point(10, 170);
            this.groupBoxCalculations.Name = "groupBoxCalculations";
            this.groupBoxCalculations.Size = new System.Drawing.Size(1172, 494);
            this.groupBoxCalculations.TabIndex = 1;
            this.groupBoxCalculations.TabStop = false;
            this.groupBoxCalculations.Text = "Детальные расчеты";

            // 
            // dataGridViewCalculations
            // 
            this.dataGridViewCalculations.AllowUserToAddRows = false;
            this.dataGridViewCalculations.AllowUserToDeleteRows = false;
            this.dataGridViewCalculations.ColumnHeadersHeightSizeMode = System.Windows.Forms.DataGridViewColumnHeadersHeightSizeMode.AutoSize;
            this.dataGridViewCalculations.Location = new System.Drawing.Point(6, 19);
            this.dataGridViewCalculations.Name = "dataGridViewCalculations";
            this.dataGridViewCalculations.ReadOnly = true;
            this.dataGridViewCalculations.RowHeadersVisible = false;
            this.dataGridViewCalculations.Size = new System.Drawing.Size(1160, 250);
            this.dataGridViewCalculations.TabIndex = 0;

            // 
            // textBoxCalculations
            // 
            this.textBoxCalculations.Location = new System.Drawing.Point(6, 275);
            this.textBoxCalculations.Multiline = true;
            this.textBoxCalculations.Name = "textBoxCalculations";
            this.textBoxCalculations.ReadOnly = true;
            this.textBoxCalculations.ScrollBars = System.Windows.Forms.ScrollBars.Vertical;
            this.textBoxCalculations.Size = new System.Drawing.Size(1160, 213);
            this.textBoxCalculations.TabIndex = 1;

            // 
            // tabPage3
            // 
            this.tabPage3.Controls.Add(this.groupBoxChapter4);
            this.tabPage3.Controls.Add(this.btnChapter4Calculate);
            this.tabPage3.Location = new System.Drawing.Point(4, 22);
            this.tabPage3.Name = "tabPage3";
            this.tabPage3.Size = new System.Drawing.Size(1192, 674);
            this.tabPage3.TabIndex = 2;
            this.tabPage3.Text = "Глава 4";
            this.tabPage3.UseVisualStyleBackColor = true;

            // 
            // groupBoxChapter4
            // 
            this.groupBoxChapter4.Controls.Add(this.textBoxChapter4);
            this.groupBoxChapter4.Location = new System.Drawing.Point(10, 50);
            this.groupBoxChapter4.Name = "groupBoxChapter4";
            this.groupBoxChapter4.Size = new System.Drawing.Size(1172, 614);
            this.groupBoxChapter4.TabIndex = 0;
            this.groupBoxChapter4.TabStop = false;
            this.groupBoxChapter4.Text = "Результаты расчетов главы 4";

            // 
            // textBoxChapter4
            // 
            this.textBoxChapter4.Dock = System.Windows.Forms.DockStyle.Fill;
            this.textBoxChapter4.Location = new System.Drawing.Point(3, 16);
            this.textBoxChapter4.Multiline = true;
            this.textBoxChapter4.Name = "textBoxChapter4";
            this.textBoxChapter4.ReadOnly = true;
            this.textBoxChapter4.ScrollBars = System.Windows.Forms.ScrollBars.Vertical;
            this.textBoxChapter4.Size = new System.Drawing.Size(1166, 595);
            this.textBoxChapter4.TabIndex = 0;

            // 
            // btnChapter4Calculate
            // 
            this.btnChapter4Calculate.Location = new System.Drawing.Point(10, 10);
            this.btnChapter4Calculate.Name = "btnChapter4Calculate";
            this.btnChapter4Calculate.Size = new System.Drawing.Size(200, 30);
            this.btnChapter4Calculate.TabIndex = 1;
            this.btnChapter4Calculate.Text = "Рассчитать главу 4";
            this.btnChapter4Calculate.UseVisualStyleBackColor = true;
            this.btnChapter4Calculate.Click += new System.EventHandler(this.btnChapter4Calculate_Click);

            // 
            // tabPage4
            // 
            this.tabPage4.Controls.Add(this.groupBoxCharts);
            this.tabPage4.Location = new System.Drawing.Point(4, 22);
            this.tabPage4.Name = "tabPage4";
            this.tabPage4.Size = new System.Drawing.Size(1192, 674);
            this.tabPage4.TabIndex = 3;
            this.tabPage4.Text = "Графики";
            this.tabPage4.UseVisualStyleBackColor = true;

            // 
            // tabPage5 (Глава 6)
            // 
            this.tabPage5 = new System.Windows.Forms.TabPage();
            this.tabPage5.Location = new System.Drawing.Point(4, 22);
            this.tabPage5.Name = "tabPage5";
            this.tabPage5.Size = new System.Drawing.Size(1192, 674);
            this.tabPage5.TabIndex = 4;
            this.tabPage5.Text = "Глава 6";
            this.tabPage5.UseVisualStyleBackColor = true;

            // элементы tabPage5
            this.groupBoxChapter6 = new System.Windows.Forms.GroupBox();
            this.textBoxChapter6 = new System.Windows.Forms.TextBox();
            this.btnChapter6Calculate = new System.Windows.Forms.Button();

            // groupBoxChapter6
            this.groupBoxChapter6.Controls.Add(this.textBoxChapter6);
            this.groupBoxChapter6.Location = new System.Drawing.Point(10, 50);
            this.groupBoxChapter6.Name = "groupBoxChapter6";
            this.groupBoxChapter6.Size = new System.Drawing.Size(1172, 614);
            this.groupBoxChapter6.TabIndex = 2;
            this.groupBoxChapter6.TabStop = false;
            this.groupBoxChapter6.Text = "Результаты расчётов главы 6 (заданное время пребывания)";

            // textBoxChapter6
            this.textBoxChapter6.Dock = System.Windows.Forms.DockStyle.Fill;
            this.textBoxChapter6.Location = new System.Drawing.Point(3, 16);
            this.textBoxChapter6.Multiline = true;
            this.textBoxChapter6.Name = "textBoxChapter6";
            this.textBoxChapter6.ReadOnly = true;
            this.textBoxChapter6.ScrollBars = System.Windows.Forms.ScrollBars.Vertical;
            this.textBoxChapter6.Size = new System.Drawing.Size(1166, 595);
            this.textBoxChapter6.TabIndex = 0;

            // btnChapter6Calculate
            this.btnChapter6Calculate.Location = new System.Drawing.Point(10, 10);
            this.btnChapter6Calculate.Name = "btnChapter6Calculate";
            this.btnChapter6Calculate.Size = new System.Drawing.Size(200, 30);
            this.btnChapter6Calculate.TabIndex = 3;
            this.btnChapter6Calculate.Text = "Рассчитать главу 6";
            this.btnChapter6Calculate.UseVisualStyleBackColor = true;
            this.btnChapter6Calculate.Click += new System.EventHandler(this.btnChapter6Calculate_Click);

            // Добавляем дочерние элементы в tabPage5
            this.tabPage5.Controls.Add(this.groupBoxChapter6);
            this.tabPage5.Controls.Add(this.btnChapter6Calculate);

            // 
            // tabPage6 (Глава 7)
            // 
            this.tabPage6 = new System.Windows.Forms.TabPage();
            this.tabPage6.Location = new System.Drawing.Point(4, 22);
            this.tabPage6.Name = "tabPage6";
            this.tabPage6.Size = new System.Drawing.Size(1192, 674);
            this.tabPage6.TabIndex = 5;
            this.tabPage6.Text = "Глава 7";
            this.tabPage6.UseVisualStyleBackColor = true;

            // элементы tabPage6
            this.groupBoxChapter7 = new System.Windows.Forms.GroupBox();
            this.textBoxChapter7 = new System.Windows.Forms.TextBox();
            this.btnChapter7Calculate = new System.Windows.Forms.Button();

            // groupBoxChapter7
            this.groupBoxChapter7.Controls.Add(this.textBoxChapter7);
            this.groupBoxChapter7.Location = new System.Drawing.Point(10, 50);
            this.groupBoxChapter7.Name = "groupBoxChapter7";
            this.groupBoxChapter7.Size = new System.Drawing.Size(1172, 614);
            this.groupBoxChapter7.TabIndex = 2;
            this.groupBoxChapter7.TabStop = false;
            this.groupBoxChapter7.Text = "Результаты расчётов главы 7 (заданная стоимость)";

            // textBoxChapter7
            this.textBoxChapter7.Dock = System.Windows.Forms.DockStyle.Fill;
            this.textBoxChapter7.Location = new System.Drawing.Point(3, 16);
            this.textBoxChapter7.Multiline = true;
            this.textBoxChapter7.Name = "textBoxChapter7";
            this.textBoxChapter7.ReadOnly = true;
            this.textBoxChapter7.ScrollBars = System.Windows.Forms.ScrollBars.Vertical;
            this.textBoxChapter7.Size = new System.Drawing.Size(1166, 595);
            this.textBoxChapter7.TabIndex = 0;

            // btnChapter7Calculate
            this.btnChapter7Calculate.Location = new System.Drawing.Point(10, 10);
            this.btnChapter7Calculate.Name = "btnChapter7Calculate";
            this.btnChapter7Calculate.Size = new System.Drawing.Size(200, 30);
            this.btnChapter7Calculate.TabIndex = 3;
            this.btnChapter7Calculate.Text = "Рассчитать главу 7";
            this.btnChapter7Calculate.UseVisualStyleBackColor = true;
            this.btnChapter7Calculate.Click += new System.EventHandler(this.btnChapter7Calculate_Click);

            // Добавляем дочерние элементы в tabPage6
            this.tabPage6.Controls.Add(this.groupBoxChapter7);
            this.tabPage6.Controls.Add(this.btnChapter7Calculate);

            // Добавляем новые вкладки в tabControl1
            this.tabControl1.Controls.Add(this.tabPage5);
            this.tabControl1.Controls.Add(this.tabPage6);


            // 
            // groupBoxCharts
            // 
            this.groupBoxCharts.Controls.Add(this.button1);
            this.groupBoxCharts.Controls.Add(this.button2);
            this.groupBoxCharts.Controls.Add(this.button3);
            this.groupBoxCharts.Location = new System.Drawing.Point(10, 10);
            this.groupBoxCharts.Name = "groupBoxCharts";
            this.groupBoxCharts.Size = new System.Drawing.Size(1172, 654);
            this.groupBoxCharts.TabIndex = 0;
            this.groupBoxCharts.TabStop = false;
            this.groupBoxCharts.Text = "Построение графиков";

            // 
            // button1
            // 
            this.button1.Location = new System.Drawing.Point(20, 30);
            this.button1.Name = "button1";
            this.button1.Size = new System.Drawing.Size(200, 40);
            this.button1.TabIndex = 0;
            this.button1.Text = "Зависимость W от λ";
            this.button1.UseVisualStyleBackColor = true;
            this.button1.Click += new System.EventHandler(this.button1_Click);

            // 
            // button2
            // 
            this.button2.Location = new System.Drawing.Point(20, 80);
            this.button2.Name = "button2";
            this.button2.Size = new System.Drawing.Size(200, 40);
            this.button2.TabIndex = 1;
            this.button2.Text = "Зависимость W от B";
            this.button2.UseVisualStyleBackColor = true;
            this.button2.Click += new System.EventHandler(this.button2_Click);

            // 
            // button3
            // 
            this.button3.Location = new System.Drawing.Point(20, 130);
            this.button3.Name = "button3";
            this.button3.Size = new System.Drawing.Size(200, 40);
            this.button3.TabIndex = 2;
            this.button3.Text = "Сравнение дисциплин";
            this.button3.UseVisualStyleBackColor = true;
            this.button3.Click += new System.EventHandler(this.button3_Click);

            // 
            // Form1
            // 
            this.AutoScaleDimensions = new System.Drawing.SizeF(6F, 13F);
            this.AutoScaleMode = System.Windows.Forms.AutoScaleMode.Font;
            this.ClientSize = new System.Drawing.Size(1200, 700);
            this.Controls.Add(this.tabControl1);
            this.Name = "Form1";
            this.Text = "SVKS - Система массового обслуживания";
            this.ResumeLayout(false);
        }
    }
}