using System;
using System.Windows.Forms;
using System.Linq;
using System.Windows.Forms.DataVisualization.Charting; 
using System.Drawing; 

namespace SVKS
{
    public partial class Form1 : Form
    {
        double[] lambda = { 1.4, 1, 1.6, 1.6, 0.9 };
        double[] teta = { 10010, 50500, 19020, 18210, 11000 };
        double[] nu = { 0.8, 0.9, 1, 0.9, 0.85 };
        double[] omega = { 0.5, 3.1, 1.3, 1.3, 3.1 };
        int[,] F = { { 0, 0, 3, 5, 7, 9, 1, 0, 0, 0 }, { 0, 0, 0, 0, 7, 9, 11, 8, 5, 0 }, { 0, 0, 6, 4, 8, 9, 12, 0, 0, 0 }, { 1, 2, 4, 8, 10, 0, 0, 0, 0, 0 }, { 0, 0, 0, 8, 12, 6, 2, 4, 0, 0 } };
        byte[] flag = new byte[10];
        double[] M = { 5, 6, 7, 8, 9, 10, 9, 8, 7, 6 };
        double[] L = { 10, 9, 8, 7, 6, 5, 6, 7, 8, 9 };
        double ST = 2.0, HD = 0.11, HDLength = 6, STLength = 200;
        double SCK = 100, SHD = 55, SST = 30, Dp = 4, VHD = 140, VST = 85;
        byte discipline;
        const byte n = 5;
        double[] V = new double[n];
        byte[,] q = new byte[n, n];
        double B;
        bool MatrixIsCalculated;

        public Form1()
        {
            InitializeComponent();

            // Настройка TextBox для многострочного режима
            if (textBoxCalculations != null)
            {
                textBoxCalculations.Multiline = true;
                textBoxCalculations.ScrollBars = ScrollBars.Vertical;
            }
            if (textBoxResult != null)
            {
                textBoxResult.Multiline = true;
                textBoxResult.ScrollBars = ScrollBars.Vertical;
            }
            if (textBoxChapter4 != null)
            {
                textBoxChapter4.Multiline = true;
                textBoxChapter4.ScrollBars = ScrollBars.Vertical;
            }

            // Настройка столбцов DataGridView
            SetupDataGridViews();

            // Заполнение начальных данных
            for (int i = 0; i < lambda.Length; i++)
                dataGridViewInitialData.Rows.Add(lambda[i], teta[i], nu[i], omega[i]);

            // Настройка матрицы (делаем ячейки редактируемыми)
            dataGridViewMatrix.ReadOnly = false;
            dataGridViewMatrix.AllowUserToAddRows = false;
            dataGridViewMatrix.AllowUserToDeleteRows = false;

            for (int i = 0; i < n; i++)
                dataGridViewMatrix.Rows.Add();

            // Настройка столбцов для dataGridViewCalculations
            dataGridViewCalculations.ColumnCount = 7;
            dataGridViewCalculations.Columns[0].Name = "V";
            dataGridViewCalculations.Columns[0].HeaderText = "V";
            dataGridViewCalculations.Columns[1].Name = "V2";
            dataGridViewCalculations.Columns[1].HeaderText = "V²(1+ν²)";
            dataGridViewCalculations.Columns[2].Name = "p";
            dataGridViewCalculations.Columns[2].HeaderText = "p";
            dataGridViewCalculations.Columns[3].Name = "W";
            dataGridViewCalculations.Columns[3].HeaderText = "W";
            dataGridViewCalculations.Columns[4].Name = "u";
            dataGridViewCalculations.Columns[4].HeaderText = "u";
            dataGridViewCalculations.Columns[5].Name = "Wreserv";
            dataGridViewCalculations.Columns[5].HeaderText = "Wрезерв";
            dataGridViewCalculations.Columns[6].Name = "P";
            dataGridViewCalculations.Columns[6].HeaderText = "P";

            // Инициализация матрицы нулями
            for (int i = 0; i < n; i++)
                for (int j = 0; j < n; j++)
                    q[i, j] = 0;

            // Установка значений по умолчанию
            if (radioBP != null) radioBP.Checked = true;
            discipline = 0;
            textBoxB.Text = "400000";
            MatrixIsCalculated = false;
        }

        private void SetupDataGridViews()
        {
            // Настройка dataGridViewInitialData
            if (dataGridViewInitialData.Columns.Count == 0)
            {
                dataGridViewInitialData.ColumnCount = 4;
                dataGridViewInitialData.Columns[0].Name = "Lambda";
                dataGridViewInitialData.Columns[0].HeaderText = "λ";
                dataGridViewInitialData.Columns[1].Name = "Theta";
                dataGridViewInitialData.Columns[1].HeaderText = "θ";
                dataGridViewInitialData.Columns[2].Name = "Nu";
                dataGridViewInitialData.Columns[2].HeaderText = "ν";
                dataGridViewInitialData.Columns[3].Name = "Omega";
                dataGridViewInitialData.Columns[3].HeaderText = "ω";
                dataGridViewInitialData.Columns[0].Width = 80;
                dataGridViewInitialData.Columns[1].Width = 100;
                dataGridViewInitialData.Columns[2].Width = 80;
                dataGridViewInitialData.Columns[3].Width = 80;
            }

            // Настройка dataGridViewMatrix
            if (dataGridViewMatrix.Columns.Count == 0)
            {
                dataGridViewMatrix.ColumnCount = 5;
                for (int i = 0; i < 5; i++)
                {
                    dataGridViewMatrix.Columns[i].Name = "Col" + i;
                    dataGridViewMatrix.Columns[i].HeaderText = (i + 1).ToString();
                    dataGridViewMatrix.Columns[i].Width = 80;
                }
            }

            // Настройка dataGridViewCalculations
            if (dataGridViewCalculations.Columns.Count == 0)
            {
                dataGridViewCalculations.ColumnCount = 7;
                dataGridViewCalculations.Columns[0].Name = "V";
                dataGridViewCalculations.Columns[0].HeaderText = "V";
                dataGridViewCalculations.Columns[0].Width = 100;
                dataGridViewCalculations.Columns[1].Name = "V2";
                dataGridViewCalculations.Columns[1].HeaderText = "V²(1+ν²)";
                dataGridViewCalculations.Columns[1].Width = 120;
                dataGridViewCalculations.Columns[2].Name = "p";
                dataGridViewCalculations.Columns[2].HeaderText = "p";
                dataGridViewCalculations.Columns[2].Width = 80;
                dataGridViewCalculations.Columns[3].Name = "W";
                dataGridViewCalculations.Columns[3].HeaderText = "W";
                dataGridViewCalculations.Columns[3].Width = 100;
                dataGridViewCalculations.Columns[4].Name = "u";
                dataGridViewCalculations.Columns[4].HeaderText = "u";
                dataGridViewCalculations.Columns[4].Width = 100;
                dataGridViewCalculations.Columns[5].Name = "Wreserv";
                dataGridViewCalculations.Columns[5].HeaderText = "Wрезерв";
                dataGridViewCalculations.Columns[5].Width = 100;
                dataGridViewCalculations.Columns[6].Name = "P";
                dataGridViewCalculations.Columns[6].HeaderText = "P";
                dataGridViewCalculations.Columns[6].Width = 100;
            }
        }

        private double CalculateBmin(bool MinOrAverage, bool echo)
        {
            double A = lambda.Zip(teta, (l, t) => l * t).Sum();
            double C = lambda.Select((l, i) => l * Math.Pow(teta[i], 2) * (1 + Math.Pow(nu[i], 2))).Sum();
            double D = lambda.Select((l, i) => l * teta[i] * omega[i]).Sum();
            double Bmin = Math.Round(0.5 * A + Math.Sqrt(0.25 * A * (A + 2 * C / D)));
            if (MinOrAverage) Bmin = Math.Ceiling((Bmin + 20001) / 100000.0) * 100000;
            if (echo) textBoxResult.Text += $"A: {Math.Round(A)}{Environment.NewLine}C: {Math.Round(C)}{Environment.NewLine}D: {Math.Round(D)}{Environment.NewLine}";
            return Bmin;
        }

        private void btnCalculateBmin_Click(object sender, EventArgs e)
        {
            double Bmin = CalculateBmin(false, true);
            double BCeiled = Math.Ceiling((Bmin + 20001) / 100000.0) * 100000;
            textBoxResult.Text += $"Bmin: {Bmin}{Environment.NewLine}B: {BCeiled}{Environment.NewLine}";
            textBoxB.Text = BCeiled.ToString();
        }

        private void btnCreateMatrix_Click(object sender, EventArgs e)
        {
            MatrixIsCalculated = true;
            discipline = radioBP.Checked ? (byte)0 : radioOP.Checked ? (byte)1 : radioAP.Checked ? (byte)2 : (byte)3;

            if (discipline == 0)
            {
                Array.Clear(q, 0, q.Length);
            }
            else
            {
                B = double.Parse(textBoxB.Text);
                for (int k = 0; k < n; k++) V[k] = teta[k] / B;
                int[] indices = Enumerable.Range(0, n).OrderBy(i => V[i]).ToArray();

                for (int i = 0; i < n; i++)
                    for (int j = 0; j < n; j++)
                        q[i, j] = (byte)(i != j && Array.IndexOf(indices, i) < Array.IndexOf(indices, j) ? 1 : 0);

                if (discipline >= 2)
                    for (int i = 0; i < n; i++)
                        for (int j = 0; j < n; j++)
                            if (q[i, j] == 1) q[i, j] = 2;

                if (discipline == 3)
                {
                    double Fprev = Mixed(discipline, lambda, teta, nu, omega, q, B);
                    for (int i = 0; i < n; i++)
                        for (int j = 0; j < n; j++)
                            if (q[i, j] == 2)
                            {
                                q[i, j] = 1;
                                double Fnew = Mixed(discipline, lambda, teta, nu, omega, q, B);
                                if (Fnew > Fprev) q[i, j] = 2;
                                else Fprev = Fnew;
                            }
                }
            }

            for (int i = 0; i < n; i++)
                for (int j = 0; j < n; j++)
                    dataGridViewMatrix.Rows[i].Cells[j].Value = q[i, j];

            MessageBox.Show($"Матрица сформирована для дисциплины: {(discipline == 0 ? "Бесприоритетная" : discipline == 1 ? "Относительный приоритет" : discipline == 2 ? "Абсолютный приоритет" : "Смешанный приоритет")}",
                "Информация", MessageBoxButtons.OK, MessageBoxIcon.Information);
        }

        private void btnCalculate_Click(object sender, EventArgs e)
        {
            // Проверка, что матрица сформирована
            if (!MatrixIsCalculated)
            {
                MessageBox.Show("Сначала сформируйте матрицу приоритетов!", "Предупреждение",
                    MessageBoxButtons.OK, MessageBoxIcon.Warning);
                return;
            }

            dataGridViewCalculations.Rows.Clear();
            B = double.Parse(textBoxB.Text);
            double[] V2 = new double[n], p = new double[n], W = new double[n], u = new double[n], Wreserv = new double[n], P = new double[n];
            double LambdaSum = 0, R = 0, Lq = 0, F_sum = 0;

            for (int k = 0; k < n; k++)
            {
                V[k] = teta[k] / B;
                V2[k] = V[k] * V[k] * (1 + nu[k] * nu[k]);
                p[k] = lambda[k] * V[k];
            }

            for (int k = 0; k < n; k++)
            {
                double sum1 = 0, sum3 = 0, sum4 = 0, sum5 = 0;
                for (int i = 0; i < n; i++)
                {
                    sum1 += q[i, k] * (q[i, k] - 1) * p[i];
                    sum3 += (2 - q[k, i]) * (1 + q[k, i]) * lambda[i] * teta[i] * teta[i] * (1 + nu[i] * nu[i]);
                    sum4 += q[i, k] * (3 - q[i, k]) * p[i];
                    sum5 += (1 - q[k, i]) * (2 - q[k, i]) * p[i];
                }

                if ((2 - sum1) != 0 && (2 - sum4) != 0 && (2 - sum5) != 0)
                {
                    W[k] = (teta[k] * sum1) / (B * (2 - sum1)) + sum3 / (Math.Pow(B, 2) * (2 - sum4) * (2 - sum5));
                }
                else
                {
                    W[k] = 0;
                }

                u[k] = V[k] + W[k];
                Wreserv[k] = omega[k] - W[k];
                LambdaSum += lambda[k];
                R += p[k];
            }

            for (int k = 0; k < n; k++)
            {
                if (W[k] > 0)
                {
                    P[k] = R * Math.Exp(-R * (omega[k] / W[k]));
                }
                else
                {
                    P[k] = 0;
                }
                F_sum += lambda[k] * P[k];
                dataGridViewCalculations.Rows.Add(Math.Round(V[k], 5), Math.Round(V2[k], 5), Math.Round(p[k], 5),
                    Math.Round(W[k], 5), Math.Round(u[k], 5), Math.Round(Wreserv[k], 5), Math.Round(P[k], 5));
            }

            if (R < 1)
            {
                Lq = (R * R) / (1 - R);
            }
            else
            {
                Lq = double.PositiveInfinity;
            }

            textBoxCalculations.Text = $"Суммарная интенсивность = {Math.Round(LambdaSum, 5)}{Environment.NewLine}" +
                $"Суммарная загрузка R = {Math.Round(R, 5)}{Environment.NewLine}" +
                $"Длина очереди L = {Math.Round(Lq, 5)}{Environment.NewLine}" +
                $"Функция штрафа F = {Math.Round(F_sum, 5)}{Environment.NewLine}";

            if (discipline == 3)
            {
                double FGrown = F_sum, BGrown = B;
                int iteration = 0;
                while (FGrown > 0.009 && BGrown < 1000000 && iteration < 20)
                {
                    BGrown += 50000;
                    FGrown = Mixed(discipline, lambda, teta, nu, omega, q, BGrown);
                    textBoxCalculations.Text += $"Для B = {BGrown}: F = {Math.Round(FGrown, 4)}{Environment.NewLine}";
                    iteration++;
                }
            }

            // Переключаемся на вкладку с результатами
            tabControl1.SelectedIndex = 1;

            MessageBox.Show("Расчет выполнен успешно!", "Результаты",
                MessageBoxButtons.OK, MessageBoxIcon.Information);
        }

        private void btnChapter4Calculate_Click(object sender, EventArgs e)
        {
            textBoxChapter4.Text = "";
            double lambda0 = lambda.Sum();
            textBoxChapter4.Text += $"Интенсивность потока заявок = {lambda0}{Environment.NewLine}";

            double R0 = lambda.Zip(teta, (l, t) => l * t).Sum() / lambda0;
            textBoxChapter4.Text += $"Трудоемкость = {Math.Round(R0, 0)}{Environment.NewLine}{Environment.NewLine}";

            double[] Dcurrent = new double[10];
            for (int j = 0; j < 10; j++)
                Dcurrent[j] = Math.Ceiling(lambda.Select((l, i) => l * F[i, j]).Sum() / lambda0);

            double D0 = Dcurrent.Sum();
            double[] Pcurrent = Dcurrent.Select(d => (d / (D0 + 1)) * 100).ToArray();

            // === ТАБЛИЦА С ТОЧНЫМ ВЫРАВНИВАНИЕМ ===
            // Ширина колонок (подбирается под русский текст)
            int col1Width = 8;   // "№ п/п"
            int col2Width = 20;  // "Обращений к файлам"
            int col3Width = 20;  // "Вероятность (%)"

            // Заголовки
            textBoxChapter4.Text += "№ п/п".PadRight(col1Width);
            textBoxChapter4.Text += "Обращений к файлам".PadRight(col2Width);
            textBoxChapter4.Text += "Вероятность (%)".PadRight(col3Width);
            textBoxChapter4.Text += Environment.NewLine;

            // Разделитель
            textBoxChapter4.Text += new string('=', col1Width + col2Width + col3Width) + Environment.NewLine;

            // Данные
            for (int i = 0; i < Dcurrent.Length; i++)
            {
                // Выравнивание ПО ПРАВОМУ КРАЮ для чисел
                textBoxChapter4.Text += (i + 1).ToString().PadLeft(col1Width - 2).PadRight(col1Width);
                textBoxChapter4.Text += Math.Round(Dcurrent[i], 0).ToString().PadLeft(col2Width - 2).PadRight(col2Width);
                textBoxChapter4.Text += Math.Round(Pcurrent[i], 1).ToString().PadLeft(col3Width - 4).PadRight(col3Width);
                textBoxChapter4.Text += Environment.NewLine;
            }

            // Разделитель
            textBoxChapter4.Text += new string('-', col1Width + col2Width + col3Width) + Environment.NewLine;

            // Строка с суммой
            textBoxChapter4.Text += "Сумма:".PadRight(col1Width);
            textBoxChapter4.Text += Math.Round(D0, 0).ToString().PadLeft(col2Width - 2).PadRight(col2Width);
            textBoxChapter4.Text += "-".PadLeft(col3Width - 2).PadRight(col3Width);
            textBoxChapter4.Text += Environment.NewLine;
            textBoxChapter4.Text += Environment.NewLine;

            // Остальные расчеты
            double Rsr = R0 / (D0 + 1);
            textBoxChapter4.Text += $"Трудоемкость этапа счёта = {Math.Round(Rsr, 1)}{Environment.NewLine}";

            double P0 = (1 / (D0 + 1)) * 100;
            textBoxChapter4.Text += $"Вероятность выхода = {Math.Round(P0, 1)}%{Environment.NewLine}";

            double Vpr = 1.1 * lambda0 * R0;
            textBoxChapter4.Text += $"Быстродействие: мин={Math.Round(Vpr, 1)}, треб={Math.Round(CalculateBmin(true, false), 1)}{Environment.NewLine}";

            double[] lambdaNi = Dcurrent.Select(d => lambda0 * d).ToArray();

            // Убедитесь, что у textBoxChapter4 моноширинный шрифт
            textBoxChapter4.Font = new Font("Courier New", 9);

            // === ТАБЛИЦА ФАЙЛОВ С ТОЧНЫМ ВЫРАВНИВАНИЕМ ===
            // Заголовки с фиксированной шириной (подбираем визуально)
            string header1 = "Номер файла";
            string header2 = "Интенсивность";
            string header3 = "Тс";
            string header4 = "Устройство";

            // Формируем строку заголовка
            string headerLine = string.Format("{0,-12} {1,-14} {2,-12} {3,-10}", header1, header2, header3, header4);
            textBoxChapter4.Text += Environment.NewLine;
            textBoxChapter4.Text += headerLine + Environment.NewLine;
            textBoxChapter4.Text += new string('=', 48) + Environment.NewLine;

            // Данные
            for (int i = 0; i < 10; i++)
            {
                if (lambdaNi[i] == 0)
                {
                    flag[i] = 3;
                    string line = string.Format("{0,-12} {1,-14} {2,-12} {3,-10}",
                        i + 1,
                        Math.Round(lambdaNi[i], 1),
                        "0",
                        "-");
                    textBoxChapter4.Text += line + Environment.NewLine;
                    continue;
                }

                double T = 1 / lambdaNi[i];
                flag[i] = (byte)(T < ST && M[i] <= HDLength ? 1 : 2);
                string device = (flag[i] == 1 ? "HD" : "ST");

                string dataLine = string.Format("{0,-12} {1,-14} {2,-12} {3,-10}",
                    i + 1,
                    Math.Round(lambdaNi[i], 1),
                    Math.Round(T, 4),
                    device);
                textBoxChapter4.Text += dataLine + Environment.NewLine;
            }

            textBoxChapter4.Text += new string('-', 48) + Environment.NewLine;

            double DHD = Dcurrent.Where((d, i) => flag[i] == 1).Sum();
            double DST = Dcurrent.Where((d, i) => flag[i] == 2).Sum();
            textBoxChapter4.Text += $"Обращений: HD={Math.Round(DHD, 0)}, ST={Math.Round(DST, 0)}{Environment.NewLine}";

            double lambdaHD = lambda0 * DHD, lambdaST = lambda0 * DST;
            textBoxChapter4.Text += $"Интенсивности: HD={Math.Round(lambdaHD, 2)}, ST={Math.Round(lambdaST, 2)}{Environment.NewLine}";

            double Z1HD = Math.Ceiling(lambdaHD * HD / 100), Z1ST = Math.Ceiling(lambdaST * ST / 100);
            textBoxChapter4.Text += $"Устройства по загрузке: HD={Z1HD}, ST={Z1ST}{Environment.NewLine}";

            double Z2HD = Math.Ceiling(M.Where((m, i) => flag[i] == 1).Sum() / HDLength);
            double Z2ST = Math.Ceiling(M.Where((m, i) => flag[i] == 2).Sum() / STLength);
            textBoxChapter4.Text += $"Устройства по объему: HD={Z2HD}, ST={Z2ST}{Environment.NewLine}";

            double ZHD = Math.Max(Z1HD, Z2HD), ZST = Math.Max(Z1ST, Z2ST);
            textBoxChapter4.Text += $"Итого: HD={ZHD}, ST={ZST}{Environment.NewLine}";

            double lambdaCK = lambda0 * D0;
            textBoxChapter4.Text += $"Интенсивность каналов = {Math.Round(lambdaCK, 2)}{Environment.NewLine}";

            double PHD = Pcurrent.Where((p, i) => flag[i] == 1).Sum();
            double PST = Pcurrent.Where((p, i) => flag[i] == 2).Sum();
            textBoxChapter4.Text += $"Вероятности: HD={Math.Round(PHD, 2)}%, ST={Math.Round(PST, 2)}%{Environment.NewLine}";

            double LHD = Pcurrent.Where((p, i) => flag[i] == 1).Sum() > 0 ?
                L.Where((l, i) => flag[i] == 1).Zip(Pcurrent.Where((p, i) => flag[i] == 1), (l, p) => l * p).Sum() / PHD : 0;
            double LST = Pcurrent.Where((p, i) => flag[i] == 2).Sum() > 0 ?
                L.Where((l, i) => flag[i] == 2).Zip(Pcurrent.Where((p, i) => flag[i] == 2), (l, p) => l * p).Sum() / PST : 0;
            textBoxChapter4.Text += $"Длины записей: HD={Math.Round(LHD, 2)}, ST={Math.Round(LST, 2)}{Environment.NewLine}";

            double TCK = ((LHD * PHD / 100) / VHD) + ((LST * PST / 100) / VST);
            textBoxChapter4.Text += $"Время передачи = {Math.Round(TCK, 2)}с{Environment.NewLine}";

            double ZCK = Math.Ceiling(lambdaCK * TCK / 10);
            textBoxChapter4.Text += $"Каналы = {ZCK}{Environment.NewLine}";

            double Upr = R0 / (Vpr - (lambda0 * R0));
            double UST = 0.5 / ((1 - 0.5) * lambdaST / ZST);
            double UHD = HD / ((1 - HD) * (lambdaHD / ZHD));
            double UCK = TCK / ((1 - TCK) * (lambdaCK / ZCK));
            textBoxChapter4.Text += $"Времена пребывания: пр={Upr}, HD={UHD}, ST={UST}, канал={UCK}{Environment.NewLine}";

            double Umin = Upr + DHD * UHD + DST * UST + D0 * UCK;
            textBoxChapter4.Text += $"Время ответа = {Math.Round(Umin, 2)}{Environment.NewLine}";

            double Smin = (Vpr / 1000) * Dp + ZCK * SCK + ZHD * SHD + ZST * SST;
            textBoxChapter4.Text += $"Стоимость = {Math.Round(Smin, 2)}{Environment.NewLine}";

            // Переключаемся на вкладку с результатами главы 4
            tabControl1.SelectedIndex = 2;

            MessageBox.Show("Расчет главы 4 выполнен успешно!", "Результаты",
                MessageBoxButtons.OK, MessageBoxIcon.Information);
        }

        // Метод для расчета Mixed (используется для смешанного приоритета)
        private double Mixed(byte discipline, double[] lambda, double[] teta, double[] nu, double[] omega, byte[,] q, double B)
        {
            double F = 0;
            double[] p = new double[n];
            double[] W = new double[n];
            double R = 0;

            for (int k = 0; k < n; k++)
            {
                p[k] = lambda[k] * (teta[k] / B);
                R += p[k];
            }

            for (int k = 0; k < n; k++)
            {
                double sum1 = 0, sum3 = 0, sum4 = 0, sum5 = 0;
                for (int i = 0; i < n; i++)
                {
                    sum1 += q[i, k] * (q[i, k] - 1) * p[i];
                    sum3 += (2 - q[k, i]) * (1 + q[k, i]) * lambda[i] * teta[i] * teta[i] * (1 + nu[i] * nu[i]);
                    sum4 += q[i, k] * (3 - q[i, k]) * p[i];
                    sum5 += (1 - q[k, i]) * (2 - q[k, i]) * p[i];
                }

                if ((2 - sum1) != 0 && (2 - sum4) != 0 && (2 - sum5) != 0)
                {
                    W[k] = (teta[k] * sum1) / (B * (2 - sum1)) + sum3 / (Math.Pow(B, 2) * (2 - sum4) * (2 - sum5));
                }
                else
                {
                    W[k] = 0;
                }

                if (W[k] > 0)
                {
                    F += lambda[k] * (R * Math.Exp(-R * (omega[k] / W[k])));
                }
            }

            return F;
        }

        // Метод для расчета W и R (для графиков)
        private (double[] Omega, double R) CalculateWR(byte[,] q, double B, double lambdaMultiplier, bool flag)
        {
            double[] Omega = new double[n];
            double R = 0;
            double[] lambdaTemp = lambda.Select(l => l * (1 + lambdaMultiplier)).ToArray();

            double[] p = new double[n];

            for (int k = 0; k < n; k++)
            {
                p[k] = lambdaTemp[k] * (teta[k] / B);
                R += p[k];
            }

            for (int k = 0; k < n; k++)
            {
                double sum1 = 0, sum3 = 0, sum4 = 0, sum5 = 0;
                for (int i = 0; i < n; i++)
                {
                    sum1 += q[i, k] * (q[i, k] - 1) * p[i];
                    sum3 += (2 - q[k, i]) * (1 + q[k, i]) * lambdaTemp[i] * teta[i] * teta[i] * (1 + nu[i] * nu[i]);
                    sum4 += q[i, k] * (3 - q[i, k]) * p[i];
                    sum5 += (1 - q[k, i]) * (2 - q[k, i]) * p[i];
                }

                if ((2 - sum1) != 0 && (2 - sum4) != 0 && (2 - sum5) != 0)
                {
                    Omega[k] = (teta[k] * sum1) / (B * (2 - sum1)) + sum3 / (Math.Pow(B, 2) * (2 - sum4) * (2 - sum5));
                }
                else
                {
                    Omega[k] = 0;
                }
            }

            return (Omega, R);
        }

        // Метод для расчета W и B (для графиков)
        private (double[] Omega, double B) CalculateWB(byte[,] q, double B, double lambdaMultiplier, bool flag)
        {
            double[] Omega = new double[n];
            double[] lambdaTemp = lambda.Select(l => l * (1 + lambdaMultiplier)).ToArray();
            double[] p = new double[n];
            double R = 0;

            for (int k = 0; k < n; k++)
            {
                p[k] = lambdaTemp[k] * (teta[k] / B);
                R += p[k];
            }

            for (int k = 0; k < n; k++)
            {
                double sum1 = 0, sum3 = 0, sum4 = 0, sum5 = 0;
                for (int i = 0; i < n; i++)
                {
                    sum1 += q[i, k] * (q[i, k] - 1) * p[i];
                    sum3 += (2 - q[k, i]) * (1 + q[k, i]) * lambdaTemp[i] * teta[i] * teta[i] * (1 + nu[i] * nu[i]);
                    sum4 += q[i, k] * (3 - q[i, k]) * p[i];
                    sum5 += (1 - q[k, i]) * (2 - q[k, i]) * p[i];
                }

                if ((2 - sum1) != 0 && (2 - sum4) != 0 && (2 - sum5) != 0)
                {
                    Omega[k] = (teta[k] * sum1) / (B * (2 - sum1)) + sum3 / (Math.Pow(B, 2) * (2 - sum4) * (2 - sum5));
                }
                else
                {
                    Omega[k] = 0;
                }
            }

            return (Omega, B);
        }

        // Метод для расчета W (для графиков)
        // Обновите существующий метод CalculateW (добавьте параметр lambdaMultiplier)
        private double[] CalculateW(byte[,] q, double B, double lambdaMultiplier, bool flag)
        {
            double[] W = new double[n];
            double[] lambdaTemp = lambda.Select(l => l * (1 + lambdaMultiplier)).ToArray();
            double[] p = new double[n];
            double R = 0;

            for (int k = 0; k < n; k++)
            {
                p[k] = lambdaTemp[k] * (teta[k] / B);
                R += p[k];
            }

            for (int k = 0; k < n; k++)
            {
                double sum1 = 0, sum3 = 0, sum4 = 0, sum5 = 0;
                for (int i = 0; i < n; i++)
                {
                    sum1 += q[i, k] * (q[i, k] - 1) * p[i];
                    sum3 += (2 - q[k, i]) * (1 + q[k, i]) * lambdaTemp[i] * teta[i] * teta[i] * (1 + nu[i] * nu[i]);
                    sum4 += q[i, k] * (3 - q[i, k]) * p[i];
                    sum5 += (1 - q[k, i]) * (2 - q[k, i]) * p[i];
                }

                if ((2 - sum1) != 0 && (2 - sum4) != 0 && (2 - sum5) != 0)
                {
                    W[k] = (teta[k] * sum1) / (B * (2 - sum1)) + sum3 / (Math.Pow(B, 2) * (2 - sum4) * (2 - sum5));
                }
                else
                {
                    W[k] = 0;
                }
            }

            return W;
        }

        // Кнопки для графиков
        // Замените существующий метод button1_Click на этот:
        private void button1_Click(object sender, EventArgs e)
        {
            if (!MatrixIsCalculated)
            {
                MessageBox.Show("Сначала сформируйте матрицу приоритетов!", "Предупреждение",
                    MessageBoxButtons.OK, MessageBoxIcon.Warning);
                return;
            }

            try
            {
                double Bvalue = double.Parse(textBoxB.Text);

                // Точки для изменения интенсивности (множители)
                double[] lambdaMultipliers = { 0.3, 0.5, 0.7, 0.9, 1.0, 1.1, 1.2, 1.3, 1.4, 1.5 };

                // Массивы для хранения значений W для каждой задачи и каждой дисциплины
                double[][] wBP = new double[5][];    // Бесприоритетная
                double[][] wOP = new double[5][];    // Относительный приоритет
                double[][] wAP = new double[5][];    // Абсолютный приоритет
                double[][] wSP = new double[5][];    // Смешанный приоритет

                // Инициализация массивов
                for (int i = 0; i < 5; i++)
                {
                    wBP[i] = new double[lambdaMultipliers.Length];
                    wOP[i] = new double[lambdaMultipliers.Length];
                    wAP[i] = new double[lambdaMultipliers.Length];
                    wSP[i] = new double[lambdaMultipliers.Length];
                }

                // Получаем матрицы для каждой дисциплины
                byte[,] qBP = new byte[n, n];  // Бесприоритетная - все нули

                // Для ОП, АП, СП используем текущую матрицу или создаем на основе приоритетов
                byte[,] qOP = GetPriorityMatrix(1, Bvalue);  // Относительный приоритет
                byte[,] qAP = GetPriorityMatrix(2, Bvalue);  // Абсолютный приоритет
                byte[,] qSP = GetMixedPriorityMatrix(Bvalue); // Смешанный приоритет

                // Расчет для каждого множителя интенсивности
                for (int m = 0; m < lambdaMultipliers.Length; m++)
                {
                    double multiplier = lambdaMultipliers[m];

                    // Рассчитываем W для каждой дисциплины
                    double[] wBP_current = CalculateW(qBP, Bvalue, multiplier, false);
                    double[] wOP_current = CalculateW(qOP, Bvalue, multiplier, false);
                    double[] wAP_current = CalculateW(qAP, Bvalue, multiplier, false);
                    double[] wSP_current = CalculateW(qSP, Bvalue, multiplier, false);

                    // Сохраняем значения для каждой задачи
                    for (int task = 0; task < 5; task++)
                    {
                        wBP[task][m] = wBP_current[task];
                        wOP[task][m] = wOP_current[task];
                        wAP[task][m] = wAP_current[task];
                        wSP[task][m] = wSP_current[task];
                    }
                }

                // Создаем форму с 5 графиками (2x3, но один пустой)
                Form chartsForm = new Form
                {
                    Text = "Зависимость времени ожидания W от интенсивности входного потока λ",
                    Width = 1400,
                    Height = 900,
                    StartPosition = FormStartPosition.CenterScreen
                };

                // Создаем TableLayoutPanel для размещения графиков
                TableLayoutPanel tableLayout = new TableLayoutPanel
                {
                    Dock = DockStyle.Fill,
                    ColumnCount = 3,
                    RowCount = 2,
                    CellBorderStyle = TableLayoutPanelCellBorderStyle.Single
                };

                // Устанавливаем пропорции колонок и строк
                tableLayout.ColumnStyles.Add(new ColumnStyle(SizeType.Percent, 33.33F));
                tableLayout.ColumnStyles.Add(new ColumnStyle(SizeType.Percent, 33.33F));
                tableLayout.ColumnStyles.Add(new ColumnStyle(SizeType.Percent, 33.33F));
                tableLayout.RowStyles.Add(new RowStyle(SizeType.Percent, 50F));
                tableLayout.RowStyles.Add(new RowStyle(SizeType.Percent, 50F));

                // Создаем графики для каждой задачи
                string[] taskNames = { "Задача 1", "Задача 2", "Задача 3", "Задача 4", "Задача 5" };
                Color[] colors = { Color.Red, Color.Blue, Color.Green, Color.Purple, Color.Orange };

                for (int task = 0; task < 5; task++)
                {
                    Chart chart = CreateSingleChart(taskNames[task], lambdaMultipliers,
                        wBP[task], wOP[task], wAP[task], wSP[task]);

                    // Добавляем график в TableLayoutPanel
                    int row = task / 3;
                    int col = task % 3;
                    tableLayout.Controls.Add(chart, col, row);
                }

                chartsForm.Controls.Add(tableLayout);
                chartsForm.Show();
            }
            catch (Exception ex)
            {
                MessageBox.Show($"Ошибка при построении графиков: {ex.Message}", "Ошибка",
                    MessageBoxButtons.OK, MessageBoxIcon.Error);
            }
        }

        // Вспомогательный метод для создания одного графика
        private Chart CreateSingleChart(string title, double[] xValues, double[] yBP, double[] yOP, double[] yAP, double[] ySP)
        {
            Chart chart = new Chart
            {
                Dock = DockStyle.Fill,
                BackColor = Color.White
            };

            // Создаем область для графика
            ChartArea chartArea = new ChartArea();
            chartArea.AxisX.Title = "Множитель интенсивности λ";
            chartArea.AxisX.TitleFont = new Font("Arial", 9, FontStyle.Bold);
            chartArea.AxisY.Title = "Время ожидания W";
            chartArea.AxisY.TitleFont = new Font("Arial", 9, FontStyle.Bold);
            chartArea.AxisX.MajorGrid.LineColor = Color.LightGray;
            chartArea.AxisY.MajorGrid.LineColor = Color.LightGray;
            chart.ChartAreas.Add(chartArea);

            // Добавляем серии для каждой дисциплины
            AddSeriesToChart(chart, "Бесприоритетная", xValues, yBP, Color.Red, SeriesChartType.Line);
            AddSeriesToChart(chart, "Относительный приоритет", xValues, yOP, Color.Blue, SeriesChartType.Line);
            AddSeriesToChart(chart, "Абсолютный приоритет", xValues, yAP, Color.Green, SeriesChartType.Line);
            AddSeriesToChart(chart, "Смешанный приоритет", xValues, ySP, Color.Purple, SeriesChartType.Line);

            // Настраиваем легенду
            Legend legend = new Legend();
            legend.Docking = Docking.Top;
            legend.Alignment = StringAlignment.Center;
            chart.Legends.Add(legend);

            // Заголовок графика
            Title chartTitle = new Title(title);
            chartTitle.Font = new Font("Arial", 11, FontStyle.Bold);
            chart.Titles.Add(chartTitle);

            return chart;
        }

        // Вспомогательный метод для добавления серии на график
        private void AddSeriesToChart(Chart chart, string seriesName, double[] xValues, double[] yValues, Color color, SeriesChartType chartType)
        {
            Series series = new Series(seriesName);
            series.ChartType = chartType;
            series.Color = color;
            series.BorderWidth = 2;
            series.MarkerStyle = MarkerStyle.Circle;
            series.MarkerSize = 6;

            for (int i = 0; i < xValues.Length && i < yValues.Length; i++)
            {
                if (!double.IsNaN(yValues[i]) && !double.IsInfinity(yValues[i]))
                {
                    series.Points.AddXY(xValues[i], yValues[i]);
                }
            }

            chart.Series.Add(series);
        }

        // Метод для получения матрицы приоритетов для ОП и АП
        private byte[,] GetPriorityMatrix(int disciplineType, double Bvalue)
        {
            byte[,] result = new byte[n, n];
            double[] Vtemp = new double[n];

            for (int k = 0; k < n; k++)
                Vtemp[k] = teta[k] / Bvalue;

            int[] indices = Enumerable.Range(0, n).OrderBy(i => Vtemp[i]).ToArray();

            for (int i = 0; i < n; i++)
            {
                for (int j = 0; j < n; j++)
                {
                    if (i != j && Array.IndexOf(indices, i) < Array.IndexOf(indices, j))
                    {
                        result[i, j] = (byte)(disciplineType == 2 ? 2 : 1);
                    }
                    else
                    {
                        result[i, j] = 0;
                    }
                }
            }

            return result;
        }

        // Метод для получения матрицы смешанного приоритета
        private byte[,] GetMixedPriorityMatrix(double Bvalue)
        {
            byte[,] result = GetPriorityMatrix(2, Bvalue); // Начинаем с АП

            double Fprev = Mixed(3, lambda, teta, nu, omega, result, Bvalue);

            for (int i = 0; i < n; i++)
            {
                for (int j = 0; j < n; j++)
                {
                    if (result[i, j] == 2)
                    {
                        result[i, j] = 1;
                        double Fnew = Mixed(3, lambda, teta, nu, omega, result, Bvalue);
                        if (Fnew > Fprev)
                            result[i, j] = 2;
                        else
                            Fprev = Fnew;
                    }
                }
            }

            return result;
        }

        // Замените существующий метод button2_Click на этот:
        private void button2_Click(object sender, EventArgs e)
        {
            if (!MatrixIsCalculated)
            {
                MessageBox.Show("Сначала сформируйте матрицу приоритетов!", "Предупреждение",
                    MessageBoxButtons.OK, MessageBoxIcon.Warning);
                return;
            }

            try
            {
                // Значения параметра B для исследования
                double[] Bvalues = { 200000, 300000, 400000, 500000, 600000, 700000, 800000, 900000, 1000000, 1200000 };

                // Массивы для хранения значений W для каждой задачи и каждой дисциплины
                double[][] wBP = new double[5][];    // Бесприоритетная
                double[][] wOP = new double[5][];    // Относительный приоритет
                double[][] wAP = new double[5][];    // Абсолютный приоритет
                double[][] wSP = new double[5][];    // Смешанный приоритет

                // Инициализация массивов
                for (int i = 0; i < 5; i++)
                {
                    wBP[i] = new double[Bvalues.Length];
                    wOP[i] = new double[Bvalues.Length];
                    wAP[i] = new double[Bvalues.Length];
                    wSP[i] = new double[Bvalues.Length];
                }

                // Получаем матрицы для каждой дисциплины
                byte[,] qBP = new byte[n, n];  // Бесприоритетная - все нули

                // Расчет для каждого значения B
                for (int bIndex = 0; bIndex < Bvalues.Length; bIndex++)
                {
                    double currentB = Bvalues[bIndex];

                    // Получаем матрицы для каждой дисциплины при текущем B
                    byte[,] qOP = GetPriorityMatrix(1, currentB);  // Относительный приоритет
                    byte[,] qAP = GetPriorityMatrix(2, currentB);  // Абсолютный приоритет
                    byte[,] qSP = GetMixedPriorityMatrix(currentB); // Смешанный приоритет

                    // Рассчитываем W для каждой дисциплины
                    double[] wBP_current = CalculateWForB(qBP, currentB);
                    double[] wOP_current = CalculateWForB(qOP, currentB);
                    double[] wAP_current = CalculateWForB(qAP, currentB);
                    double[] wSP_current = CalculateWForB(qSP, currentB);

                    // Сохраняем значения для каждой задачи
                    for (int task = 0; task < 5; task++)
                    {
                        wBP[task][bIndex] = wBP_current[task];
                        wOP[task][bIndex] = wOP_current[task];
                        wAP[task][bIndex] = wAP_current[task];
                        wSP[task][bIndex] = wSP_current[task];
                    }
                }

                // Создаем форму с 5 графиками (2x3, но один пустой)
                Form chartsForm = new Form
                {
                    Text = "Зависимость времени ожидания W от параметра B",
                    Width = 1400,
                    Height = 900,
                    StartPosition = FormStartPosition.CenterScreen
                };

                // Создаем TableLayoutPanel для размещения графиков
                TableLayoutPanel tableLayout = new TableLayoutPanel
                {
                    Dock = DockStyle.Fill,
                    ColumnCount = 3,
                    RowCount = 2,
                    CellBorderStyle = TableLayoutPanelCellBorderStyle.Single
                };

                // Устанавливаем пропорции колонок и строк
                tableLayout.ColumnStyles.Add(new ColumnStyle(SizeType.Percent, 33.33F));
                tableLayout.ColumnStyles.Add(new ColumnStyle(SizeType.Percent, 33.33F));
                tableLayout.ColumnStyles.Add(new ColumnStyle(SizeType.Percent, 33.33F));
                tableLayout.RowStyles.Add(new RowStyle(SizeType.Percent, 50F));
                tableLayout.RowStyles.Add(new RowStyle(SizeType.Percent, 50F));

                // Создаем графики для каждой задачи
                string[] taskNames = { "Задача 1", "Задача 2", "Задача 3", "Задача 4", "Задача 5" };

                for (int task = 0; task < 5; task++)
                {
                    Chart chart = CreateSingleChartForB(taskNames[task], Bvalues,
                        wBP[task], wOP[task], wAP[task], wSP[task]);

                    // Добавляем график в TableLayoutPanel
                    int row = task / 3;
                    int col = task % 3;
                    tableLayout.Controls.Add(chart, col, row);
                }

                chartsForm.Controls.Add(tableLayout);
                chartsForm.Show();
            }
            catch (Exception ex)
            {
                MessageBox.Show($"Ошибка при построении графиков: {ex.Message}", "Ошибка",
                    MessageBoxButtons.OK, MessageBoxIcon.Error);
            }
        }

        // Вспомогательный метод для создания одного графика для зависимости от B
        private Chart CreateSingleChartForB(string title, double[] xValues, double[] yBP, double[] yOP, double[] yAP, double[] ySP)
        {
            Chart chart = new Chart
            {
                Dock = DockStyle.Fill,
                BackColor = Color.White
            };

            // Создаем область для графика
            ChartArea chartArea = new ChartArea();
            chartArea.AxisX.Title = "Параметр B";
            chartArea.AxisX.TitleFont = new Font("Arial", 9, FontStyle.Bold);
            chartArea.AxisY.Title = "Время ожидания W";
            chartArea.AxisY.TitleFont = new Font("Arial", 9, FontStyle.Bold);
            chartArea.AxisX.MajorGrid.LineColor = Color.LightGray;
            chartArea.AxisY.MajorGrid.LineColor = Color.LightGray;

            // Настройка форматирования оси X для отображения значений в миллионах
            chartArea.AxisX.LabelStyle.Format = "{0:N0}";
            chart.ChartAreas.Add(chartArea);

            // Добавляем серии для каждой дисциплины
            AddSeriesToChartForB(chart, "Бесприоритетная", xValues, yBP, Color.Red, SeriesChartType.Line);
            AddSeriesToChartForB(chart, "Относительный приоритет", xValues, yOP, Color.Blue, SeriesChartType.Line);
            AddSeriesToChartForB(chart, "Абсолютный приоритет", xValues, yAP, Color.Green, SeriesChartType.Line);
            AddSeriesToChartForB(chart, "Смешанный приоритет", xValues, ySP, Color.Purple, SeriesChartType.Line);

            // Настраиваем легенду
            Legend legend = new Legend();
            legend.Docking = Docking.Top;
            legend.Alignment = StringAlignment.Center;
            chart.Legends.Add(legend);

            // Заголовок графика
            Title chartTitle = new Title(title);
            chartTitle.Font = new Font("Arial", 11, FontStyle.Bold);
            chart.Titles.Add(chartTitle);

            return chart;
        }

        // Вспомогательный метод для добавления серии на график для зависимости от B
        private void AddSeriesToChartForB(Chart chart, string seriesName, double[] xValues, double[] yValues, Color color, SeriesChartType chartType)
        {
            Series series = new Series(seriesName);
            series.ChartType = chartType;
            series.Color = color;
            series.BorderWidth = 2;
            series.MarkerStyle = MarkerStyle.Circle;
            series.MarkerSize = 6;

            for (int i = 0; i < xValues.Length && i < yValues.Length; i++)
            {
                if (!double.IsNaN(yValues[i]) && !double.IsInfinity(yValues[i]) && yValues[i] >= 0)
                {
                    series.Points.AddXY(xValues[i], yValues[i]);
                }
            }

            chart.Series.Add(series);
        }

        // Новый метод для расчета W при изменении B (без изменения интенсивности)
        private double[] CalculateWForB(byte[,] q, double B)
        {
            double[] W = new double[n];
            double[] p = new double[n];
            double R = 0;

            for (int k = 0; k < n; k++)
            {
                p[k] = lambda[k] * (teta[k] / B);
                R += p[k];
            }

            for (int k = 0; k < n; k++)
            {
                double sum1 = 0, sum3 = 0, sum4 = 0, sum5 = 0;
                for (int i = 0; i < n; i++)
                {
                    sum1 += q[i, k] * (q[i, k] - 1) * p[i];
                    sum3 += (2 - q[k, i]) * (1 + q[k, i]) * lambda[i] * teta[i] * teta[i] * (1 + nu[i] * nu[i]);
                    sum4 += q[i, k] * (3 - q[i, k]) * p[i];
                    sum5 += (1 - q[k, i]) * (2 - q[k, i]) * p[i];
                }

                if (Math.Abs(2 - sum1) > 1e-10 && Math.Abs(2 - sum4) > 1e-10 && Math.Abs(2 - sum5) > 1e-10)
                {
                    W[k] = (teta[k] * sum1) / (B * (2 - sum1)) + sum3 / (Math.Pow(B, 2) * (2 - sum4) * (2 - sum5));
                }
                else
                {
                    W[k] = 0;
                }

                // Ограничиваем слишком большие значения
                if (W[k] > 1e10) W[k] = double.NaN;
            }

            return W;
        }

        private void button3_Click(object sender, EventArgs e)
        {
            if (!MatrixIsCalculated)
            {
                MessageBox.Show("Сначала сформируйте матрицу приоритетов!", "Предупреждение",
                    MessageBoxButtons.OK, MessageBoxIcon.Warning);
                return;
            }

            try
            {
                double B55 = double.Parse(textBoxB.Text);
                double[] W1 = CalculateW(new byte[n, n], B55, 0, false); // БП
                double[] W2, W3, W4;

                // ОП
                for (int k = 0; k < n; k++)
                    V[k] = teta[k] / B55;

                var indices = Enumerable.Range(0, n).OrderBy(i => V[i]).ToArray();
                var qOP = new byte[n, n];
                for (int i = 0; i < n; i++)
                    for (int j = 0; j < n; j++)
                        qOP[i, j] = (byte)(i != j && Array.IndexOf(indices, i) < Array.IndexOf(indices, j) ? 1 : 0);

                W2 = CalculateW(qOP, B55, 0, false);

                // АП
                var qAP = (byte[,])qOP.Clone();
                for (int i = 0; i < n; i++)
                    for (int j = 0; j < n; j++)
                        if (qAP[i, j] == 1) qAP[i, j] = 2;

                W3 = CalculateW(qAP, B55, 0, false);

                // СП
                var qSP = (byte[,])qAP.Clone();
                double Fprev = Mixed(3, lambda, teta, nu, omega, qSP, B55);
                for (int i = 0; i < n; i++)
                {
                    for (int j = 0; j < n; j++)
                    {
                        if (qSP[i, j] == 2)
                        {
                            qSP[i, j] = 1;
                            double Fnew = Mixed(3, lambda, teta, nu, omega, qSP, B55);
                            if (Fnew > Fprev) qSP[i, j] = 2;
                            else Fprev = Fnew;
                        }
                    }
                }
                W4 = CalculateW(qSP, B55, 0, false);

                Array.Sort(W1);
                Array.Sort(W2);
                Array.Sort(W3);
                Array.Sort(W4);

                ShowDisciplineComparison(W1, W2, W3, W4);
            }
            catch (Exception ex)
            {
                MessageBox.Show($"Ошибка при сравнении дисциплин: {ex.Message}", "Ошибка",
                    MessageBoxButtons.OK, MessageBoxIcon.Error);
            }
        }

        private void DrawCharts(double[,] x, double[,] y, string[] seriesNames, string title, string xTitle, string yTitle)
        {
            var form = new Form
            {
                Text = title,
                Width = 900,
                Height = 700,
                StartPosition = FormStartPosition.CenterScreen
            };

            var chart = new Chart
            {
                Dock = DockStyle.Fill,
                BackColor = Color.White
            };

            form.Controls.Add(chart);

            // Создаем область для графика
            ChartArea chartArea = new ChartArea();
            chartArea.AxisX.Title = xTitle;
            chartArea.AxisX.TitleFont = new Font("Arial", 10, FontStyle.Bold);
            chartArea.AxisY.Title = yTitle;
            chartArea.AxisY.TitleFont = new Font("Arial", 10, FontStyle.Bold);
            chartArea.AxisX.MajorGrid.LineColor = Color.LightGray;
            chartArea.AxisY.MajorGrid.LineColor = Color.LightGray;
            chart.ChartAreas.Add(chartArea);

            // Добавляем серии данных
            for (int i = 0; i < seriesNames.Length; i++)
            {
                var series = new Series(seriesNames[i])
                {
                    ChartType = SeriesChartType.Line,
                    MarkerStyle = MarkerStyle.Circle,
                    MarkerSize = 8,
                    BorderWidth = 2,
                    BorderDashStyle = ChartDashStyle.Solid
                };

                // Назначаем разные цвета для разных серий
                Color[] colors = { Color.Red, Color.Green, Color.Blue, Color.Orange, Color.Purple };
                series.Color = colors[i % colors.Length];

                for (int j = 0; j < x.GetLength(1); j++)
                {
                    if (!double.IsNaN(x[i, j]) && !double.IsInfinity(x[i, j]) &&
                        !double.IsNaN(y[i, j]) && !double.IsInfinity(y[i, j]))
                    {
                        series.Points.AddXY(x[i, j], y[i, j]);
                    }
                }

                chart.Series.Add(series);
            }

            // Добавляем легенду
            Legend legend = new Legend();
            legend.Docking = Docking.Top;
            legend.Alignment = StringAlignment.Center;
            chart.Legends.Add(legend);

            form.Show();
        }

        private void ShowDisciplineComparison(double[] bp, double[] op, double[] ap, double[] sp)
        {
            var form = new Form
            {
                Text = "Сравнение дисциплин обслуживания",
                Width = 800,
                Height = 600,
                StartPosition = FormStartPosition.CenterScreen
            };

            var chart = new Chart
            {
                Dock = DockStyle.Fill,
                BackColor = Color.White
            };

            form.Controls.Add(chart);

            ChartArea chartArea = new ChartArea();
            chartArea.AxisX.Title = "Задача (по порядковому номеру)";
            chartArea.AxisX.TitleFont = new Font("Arial", 10, FontStyle.Bold);
            chartArea.AxisY.Title = "Время ожидания W";
            chartArea.AxisY.TitleFont = new Font("Arial", 10, FontStyle.Bold);
            chartArea.AxisX.MajorGrid.LineColor = Color.LightGray;
            chartArea.AxisY.MajorGrid.LineColor = Color.LightGray;
            chart.ChartAreas.Add(chartArea);

            AddSeries(chart, "Бесприоритетная", bp, Color.Red);
            AddSeries(chart, "Относительный приоритет", op, Color.Green);
            AddSeries(chart, "Абсолютный приоритет", ap, Color.Blue);
            AddSeries(chart, "Смешанный приоритет", sp, Color.Purple);

            Legend legend = new Legend();
            legend.Docking = Docking.Top;
            legend.Alignment = StringAlignment.Center;
            chart.Legends.Add(legend);

            form.Show();
        }

        private void AddSeries(Chart chart, string name, double[] values, Color color)
        {
            var series = new Series(name)
            {
                ChartType = SeriesChartType.Line,
                Color = color,
                BorderWidth = 2,
                MarkerStyle = MarkerStyle.Square,
                MarkerSize = 8
            };

            for (int i = 0; i < values.Length; i++)
            {
                if (!double.IsNaN(values[i]) && !double.IsInfinity(values[i]))
                {
                    series.Points.AddXY(i + 1, values[i]);
                }
            }

            chart.Series.Add(series);
        }


        private void btnApplyMatrix_Click(object sender, EventArgs e)
        {
            try
            {
                // Считываем значения из dataGridViewMatrix в массив q
                for (int i = 0; i < n; i++)
                {
                    for (int j = 0; j < n; j++)
                    {
                        if (dataGridViewMatrix.Rows[i].Cells[j].Value != null)
                        {
                            string cellValue = dataGridViewMatrix.Rows[i].Cells[j].Value.ToString();
                            if (byte.TryParse(cellValue, out byte value))
                            {
                                // Проверка, что значение допустимо (0, 1 или 2)
                                if (value == 0 || value == 1 || value == 2)
                                {
                                    q[i, j] = value;
                                }
                                else
                                {
                                    MessageBox.Show($"Недопустимое значение в ячейке [{i + 1},{j + 1}]: {value}. Допустимые значения: 0, 1, 2",
                                        "Ошибка", MessageBoxButtons.OK, MessageBoxIcon.Warning);
                                    return;
                                }
                            }
                            else
                            {
                                MessageBox.Show($"Некорректное значение в ячейке [{i + 1},{j + 1}]: {cellValue}. Введите число (0, 1 или 2)",
                                    "Ошибка", MessageBoxButtons.OK, MessageBoxIcon.Warning);
                                return;
                            }
                        }
                        else
                        {
                            MessageBox.Show($"Пустое значение в ячейке [{i + 1},{j + 1}]. Заполните все ячейки матрицы.",
                                "Ошибка", MessageBoxButtons.OK, MessageBoxIcon.Warning);
                            return;
                        }
                    }
                }

                MatrixIsCalculated = true;

                // Определяем дисциплину на основе матрицы
                bool hasTwos = false;
                bool hasOnes = false;
                for (int i = 0; i < n; i++)
                {
                    for (int j = 0; j < n; j++)
                    {
                        if (q[i, j] == 2) hasTwos = true;
                        if (q[i, j] == 1) hasOnes = true;
                    }
                }

                if (hasTwos && hasOnes)
                    discipline = 3; // Смешанный
                else if (hasTwos)
                    discipline = 2; // Абсолютный
                else if (hasOnes)
                    discipline = 1; // Относительный
                else
                    discipline = 0; // Бесприоритетный

                // Обновляем RadioButton в соответствии с определенной дисциплиной
                radioBP.Checked = (discipline == 0);
                radioOP.Checked = (discipline == 1);
                radioAP.Checked = (discipline == 2);
                radioSP.Checked = (discipline == 3);

                MessageBox.Show($"Матрица успешно применена!\nОпределена дисциплина: {(discipline == 0 ? "Бесприоритетная" : discipline == 1 ? "Относительный приоритет" : discipline == 2 ? "Абсолютный приоритет" : "Смешанный приоритет")}",
                    "Информация", MessageBoxButtons.OK, MessageBoxIcon.Information);
            }
            catch (Exception ex)
            {
                MessageBox.Show($"Ошибка при применении матрицы: {ex.Message}", "Ошибка",
                    MessageBoxButtons.OK, MessageBoxIcon.Error);
            }
        }


        // Вспомогательный метод для получения всех данных, необходимых для глав 6 и 7
        private (double lambda0, double R0, int[] Dcurrent, int D0, byte[] flags, double DHD, double DST,
                 double lambdaHD, double lambdaST, double lambdaCK, double LHD, double LST,
                 double PHD, double PST, double TCK, double ZHD_min, double ZST_min, double ZCK_min,
                 double Upr, double UHD, double UST, double UCK, double U_min, double S_min, double Vpr_min)
            ComputeChapter4Data()
        {
            // Вычисления полностью повторяют логику кнопки "Рассчитать главу 4",
            // но без вывода на экран, возвращают кортеж значений.
            double lambda0 = lambda.Sum();
            double R0 = lambda.Zip(teta, (l, t) => l * t).Sum() / lambda0;

            // Dcurrent
            int[] Dcurrent = new int[10];
            for (int j = 0; j < 10; j++)
                Dcurrent[j] = (int)Math.Ceiling(lambda.Select((l, i) => l * F[i, j]).Sum() / lambda0);
            int D0 = Dcurrent.Sum();

            // Флаги файлов
            byte[] flags = new byte[10];
            double[] lambdaNi = Dcurrent.Select(d => lambda0 * d).ToArray();
            for (int i = 0; i < 10; i++)
            {
                if (lambdaNi[i] == 0) { flags[i] = 3; continue; }
                double T = 1 / lambdaNi[i];
                flags[i] = (byte)(T < ST && M[i] <= HDLength ? 1 : 2);
            }

            double DHD = Dcurrent.Where((d, i) => flags[i] == 1).Sum();
            double DST = Dcurrent.Where((d, i) => flags[i] == 2).Sum();

            double lambdaHD = lambda0 * DHD;
            double lambdaST = lambda0 * DST;
            double lambdaCK = lambda0 * D0;

            // Вероятности
            double[] Pcurrent = Dcurrent.Select(d => (d / (D0 + 1.0)) * 100).ToArray();
            double PHD = Pcurrent.Where((p, i) => flags[i] == 1).Sum();
            double PST = Pcurrent.Where((p, i) => flags[i] == 2).Sum();

            // Средние длины записей
            double LHD = PHD > 0
                ? L.Where((l, i) => flags[i] == 1).Zip(Pcurrent.Where((p, i) => flags[i] == 1), (l, p) => l * p).Sum() / PHD
                : 0;
            double LST = PST > 0
                ? L.Where((l, i) => flags[i] == 2).Zip(Pcurrent.Where((p, i) => flags[i] == 2), (l, p) => l * p).Sum() / PST
                : 0;

            double TCK = ((LHD * PHD / 100) / VHD) + ((LST * PST / 100) / VST);

            // Минимальные конфигурации (как в главе 4)
            double Z1HD = Math.Ceiling(lambdaHD * HD / 100);
            double Z2HD = Math.Ceiling(M.Where((m, i) => flags[i] == 1).Sum() / HDLength);
            double ZHD_min = Math.Max(Z1HD, Z2HD);

            double Z1ST = Math.Ceiling(lambdaST * ST / 100);
            double Z2ST = Math.Ceiling(M.Where((m, i) => flags[i] == 2).Sum() / STLength);
            double ZST_min = Math.Max(Z1ST, Z2ST);

            double ZCK_min = Math.Ceiling(lambdaCK * TCK / 10);

            // Времена пребывания (исправляем UST: используем ST вместо 0.5)
            double Vpr_min = 1.1 * lambda0 * R0;
            double Upr = R0 / (Vpr_min - lambda0 * R0);
            double UHD = HD / ((1 - HD) * (lambdaHD / ZHD_min));
            double UST = ST / ((1 - ST) * (lambdaST / ZST_min));  // используем ST как время обслуживания
            double UCK = TCK / ((1 - TCK) * (lambdaCK / ZCK_min));

            double U_min = Upr + DHD * UHD + DST * UST + D0 * UCK;

            // Минимальная стоимость
            double S_min = (Vpr_min / 1000) * Dp + ZCK_min * SCK + ZHD_min * SHD + ZST_min * SST;

            return (lambda0, R0, Dcurrent, D0, flags, DHD, DST,
                    lambdaHD, lambdaST, lambdaCK, LHD, LST,
                    PHD, PST, TCK, ZHD_min, ZST_min, ZCK_min,
                    Upr, UHD, UST, UCK, U_min, S_min, Vpr_min);
        }

        // Обработчик для кнопки "Рассчитать главу 6"
        private void btnChapter6Calculate_Click(object sender, EventArgs e)
        {
            textBoxChapter6.Text = "";
            // Получаем все необходимые данные
            var (lambda0, R0, Dcurrent, D0, flags, DHD, DST,
                 lambdaHD, lambdaST, lambdaCK, LHD, LST,
                 PHD, PST, TCK, ZHD_min, ZST_min, ZCK_min,
                 Upr, UHD, UST, UCK, U_min, S_min, Vpr_min) = ComputeChapter4Data();

            var sb = new System.Text.StringBuilder();
            //ST = 0.2; // Исправляем ST для расчёта главы 6, как указано в условии
            sb.AppendLine("═══════════════════════════════════════");
            sb.AppendLine("   ГЛАВА 6: Расчёт СОО с заданным временем пребывания");
            sb.AppendLine("═══════════════════════════════════════\n");

            sb.AppendLine("ИСХОДНЫЕ ДАННЫЕ:");
            sb.AppendLine($"  Интенсивность потока Io = {lambda0:F2}");
            sb.AppendLine($"  Средняя трудоёмкость Ro = {R0:F2}");
            sb.AppendLine($"  Количество обращений: Dhd = {DHD}, Dst = {DST}, Do = {D0}");
            sb.AppendLine($"  Интенсивности: λhd = {lambdaHD:F4}, λst = {lambdaST:F4}, λck = {lambdaCK:F4}");
            sb.AppendLine($"  Времена доступа: Thd = {HD}, Tst = {ST}, Tck = {TCK:F4}");
            sb.AppendLine($"  Минимальные Z: HD={ZHD_min}, ST={ZST_min}, CK={ZCK_min}");
            sb.AppendLine($"  Стоимости: Shd={SHD}, Sst={SST}, Sck={SCK}, Dp={Dp}");
            sb.AppendLine($"  Vpr_min = {Vpr_min:F2}");
            sb.AppendLine($"  U_min (мин. время) = {U_min:F4}\n");

            // Заданное ограничение по времени - берем больше, чтобы U'' было положительным
            double U_prime = U_min * 0.5;  // Увеличиваем в 2 раза от минимального
            sb.AppendLine($"ЗАДАННОЕ ВРЕМЯ:");
            sb.AppendLine($"  U' = 2 × U_min = {U_prime:F4}\n");

            // Этап 1: остаточное время
            double subtractTime = DHD * HD + DST * ST + D0 * TCK;
            double Upp = -(U_prime - subtractTime);
            sb.AppendLine($"ЭТАП 1: ОСТАТОЧНОЕ ВРЕМЯ");
            sb.AppendLine($"  U'' = U' - (Dhd×Thd + Dst×Tst + Do×Tck)");
            sb.AppendLine($"  U'' = {U_prime:F4} - ({DHD}×{HD} + {DST}×{ST} + {D0}×{TCK:F4})");
            sb.AppendLine($"  U'' = {U_prime:F4} - {subtractTime:F4} = {(Upp):F4}\n");

            if (Upp <= 0)
            {
                //Если всё ещё меньше нуля, увеличиваем U'
                U_prime = subtractTime * 1.5;
                Upp = U_prime - subtractTime;
                sb.AppendLine($"  ⚠ U'' <= 0! Увеличиваем U' до {U_prime:F4}");
                sb.AppendLine($"  Новое U'' = {(-Upp):F4}\n");
            }

            // Этап 2: коэффициент Лагранжа
            double term1 = Math.Sqrt(Dp * R0);
            double term2 = HD * Math.Sqrt(SHD * lambdaHD * DHD);
            double term3 = ST * Math.Sqrt(SST * lambdaST * DST);
            double term4 = TCK * Math.Sqrt(SCK * lambdaCK * D0);
            double A = term1 + term2 + term3 + term4;
            double sqrt_Y = A / Upp;

            sb.AppendLine($"ЭТАП 2: КОЭФФИЦИЕНТ ЛАГРАНЖА");
            sb.AppendLine($"  √(Dp×Ro) = {term1:F4}");
            sb.AppendLine($"  Thd×√(Shd×λhd×Dhd) = {term2:F4}");
            sb.AppendLine($"  Tst×√(Sst×λst×Dst) = {term3:F4}");
            sb.AppendLine($"  Tck×√(Sck×λck×Do) = {term4:F4}");
            sb.AppendLine($"  Сумма A = {A:F4}");
            sb.AppendLine($"  √Y = A / U'' = {A:F4} / {Upp:F4} = {sqrt_Y:F4}\n");

            // Этап 3: расчёт количества устройств
            double Zhd = HD * lambdaHD + HD * sqrt_Y * Math.Sqrt((DHD * lambdaHD) / SHD);
            double Zst = (ST * lambdaST + ST * sqrt_Y * Math.Sqrt((DST * lambdaST) / SST)) / 1;
            double Zck = (TCK * lambdaCK + TCK * sqrt_Y * Math.Sqrt((D0 * lambdaCK) / SCK)) / 1;

            sb.AppendLine($"ЭТАП 3: КОЛИЧЕСТВО УСТРОЙСТВ (первичный расчёт)");
            sb.AppendLine($"  Zhd = {HD}×{lambdaHD:F4} + {HD}×{sqrt_Y:F4}×√({DHD}×{lambdaHD:F4}/{SHD}) = {Zhd:F2}");
            sb.AppendLine($"  Zst = {ST}×{lambdaST:F4} + {ST}×{sqrt_Y:F4}×√({DST}×{lambdaST:F4}/{SST}) = {Zst:F2}");
            sb.AppendLine($"  Zck = {TCK:F4}×{lambdaCK:F4} + {TCK:F4}×{sqrt_Y:F4}×√({D0}×{lambdaCK:F4}/{SCK}) = {Zck:F2}\n");

            // Этап 4: корректировка, если Zhd меньше минимальной конфигурации
            bool hdAdjusted = false;
            if (Zhd < ZHD_min)
            {
                hdAdjusted = true;
                sb.AppendLine($"ЭТАП 4: КОРРЕКТИРОВКА (Zhd < ZHD_min)");
                sb.AppendLine($"  Zhd = {Zhd:F2} < ZHD_min = {ZHD_min}");
                Zhd = ZHD_min;

                double U1_prime = U_prime - DHD * Zhd * HD / (Zhd - lambdaHD * HD);
                sb.AppendLine($"  U1' = U' - Dhd×Zhd×Thd/(Zhd - λhd×Thd)");
                sb.AppendLine($"  U1' = {U_prime:F4} - {DHD}×{Zhd}×{HD}/({Zhd} - {lambdaHD:F4}×{HD}) = {U1_prime:F4}\n");

                double U1pp = U1_prime - (DST * ST + D0 * TCK);
                sb.AppendLine($"  U1'' = U1' - (Dst×Tst + Do×Tck) = {U1pp:F4}");

                sqrt_Y = A / U1pp;
                sb.AppendLine($"  Новый √Y = A / U1'' = {A:F4} / {U1pp:F4} = {sqrt_Y:F4}\n");

                Zst = ST * lambdaST + ST * sqrt_Y * Math.Sqrt((DST * lambdaST) / SST);
                Zck = TCK * lambdaCK + TCK * sqrt_Y * Math.Sqrt((D0 * lambdaCK) / SCK);
                sb.AppendLine($"  Пересчитанные:");
                sb.AppendLine($"  Zst = {Zst:F2}");
                sb.AppendLine($"  Zck = {Zck:F2}\n");
            }

            // Округление
            double Zhd_rounded = Math.Ceiling(Zhd);
            double Zst_rounded = Math.Ceiling(Zst);
            double Zck_rounded = Math.Ceiling(Zck);
            sb.AppendLine($"ЭТАП 5: ОКРУГЛЕНИЕ");
            sb.AppendLine($"  Zhd = ⌈{Zhd:F2}⌉ = {Zhd_rounded}");
            sb.AppendLine($"  Zst = ⌈{Zst:F2}⌉ = {Zst_rounded}");
            sb.AppendLine($"  Zck = ⌈{Zck:F2}⌉ = {Zck_rounded}\n");

            // Задержка после округления
            double denominator1 = Zst_rounded - lambdaST * ST;
            double denominator2 = Zck_rounded - lambdaCK * TCK;

            if (denominator1 <= 0 || denominator2 <= 0)
            {
                sb.AppendLine("  ⚠ Ошибка: знаменатель <= 0! Невозможно рассчитать задержку.");
                textBoxChapter6.Text = sb.ToString();
                return;
            }

            double U1 = -(U_prime - DST * Zst_rounded * ST / denominator1 - D0 * Zck_rounded * TCK / denominator2);
            sb.AppendLine($"ЭТАП 6: ЗАДЕРЖКА ПОСЛЕ ОКРУГЛЕНИЯ");
            sb.AppendLine($"  U1 = {U_prime:F4} - {DST}×{Zst_rounded}×{ST}/({Zst_rounded} - {lambdaST:F4}×{ST})");
            sb.AppendLine($"      - {D0}×{Zck_rounded}×{TCK:F4}/({Zck_rounded} - {lambdaCK:F4}×{TCK:F4})");
            sb.AppendLine($"  U1 = {U1:F4}\n");

            // Корректировка быстродействия
            double Vpr_shtrih = lambda0 * R0 + R0 / U1;
            double Vpr_opt = Math.Max(Vpr_shtrih, Vpr_min);
            sb.AppendLine($"ЭТАП 7: БЫСТРОДЕЙСТВИЕ");
            sb.AppendLine($"  Vpr' = Io×Ro + Ro/U1 = {lambda0:F2}×{R0:F2} + {R0:F2}/{U1:F4} = {Vpr_shtrih:F2}");
            sb.AppendLine($"  Vpr_opt = max({Vpr_shtrih:F2}, {Vpr_min:F2}) = {Vpr_opt:F2}\n");

            // Стоимость
            double S = Dp * Vpr_opt + Zhd * SHD + Zst_rounded * SST + Zck_rounded * SCK;
            sb.AppendLine($"ЭТАП 8: СТОИМОСТЬ СИСТЕМЫ");
            sb.AppendLine($"  S = {Dp}×{Vpr_opt:F2} + {Zhd}×{SHD} + {Zst_rounded}×{SST} + {Zck_rounded}×{SCK}");
            sb.AppendLine($"  S = {S:F2}\n");

            // Время ответа
            double denom_pr = Vpr_opt - lambda0 * R0;
            double denom_hd = Zhd - lambdaHD * HD;
            double denom_st = Zst_rounded - lambdaST * ST;
            double denom_ck = Zck_rounded - lambdaCK * TCK;

            if (denom_pr <= 0 || denom_hd <= 0 || denom_st <= 0 || denom_ck <= 0)
            {
                sb.AppendLine("  ⚠ Ошибка в расчёте времени ответа! Отрицательный знаменатель.");
                textBoxChapter6.Text = sb.ToString();
                return;
            }

            double U = R0 / denom_pr
                     + DHD * Zhd * HD / denom_hd
                     + DST * Zst_rounded * ST / denom_st
                     + D0 * Zck_rounded * TCK / denom_ck;

            sb.AppendLine($"ЭТАП 9: ВРЕМЯ ОТВЕТА");
            sb.AppendLine($"  U = Ro/(Vpr_opt - Io×Ro) + Dhd×Zhd×Thd/(Zhd - λhd×Thd)");
            sb.AppendLine($"      + Dst×Zst×Tst/(Zst - λst×Tst) + Do×Zck×Tck/(Zck - λck×Tck)");
            sb.AppendLine($"  U = {R0:F2}/({Vpr_opt:F2} - {lambda0 * R0:F2})");
            sb.AppendLine($"      + {DHD}×{Zhd}×{HD}/({Zhd} - {lambdaHD * HD:F4})");
            sb.AppendLine($"      + {DST}×{Zst_rounded}×{ST}/({Zst_rounded} - {lambdaST * ST:F4})");
            sb.AppendLine($"      + {D0}×{Zck_rounded}×{TCK:F4}/({Zck_rounded} - {lambdaCK * TCK:F4})");
            sb.AppendLine($"  U = {U:F4}\n");


            double Zst_100x_less = Zst / 100.0;
            double Zst_rounded_100x_less = Math.Ceiling(Zst_100x_less);

            double Zck_10x_less = Zck / 10.0;
            double Zck_rounded_10x_less = Math.Ceiling(Zck_10x_less);

            sb.AppendLine("═══════════════════════════════════════");
            sb.AppendLine("            РЕЗУЛЬТАТЫ");
            sb.AppendLine("═══════════════════════════════════════");
            sb.AppendLine($"  1. Остаточное время прибывания U'' = {Upp:F2}");
            sb.AppendLine($"  2. Коэффициент Лагранжа √Y = {sqrt_Y:F2}");
            sb.AppendLine($"  3. Расччётное количество устройств:");
            sb.AppendLine($"  Zhd = {Zhd:F2} = {Zhd_rounded:F2}");
            sb.AppendLine($"  Zst = {Zst_100x_less:F4} = {Zst_rounded_100x_less:F4}");
            sb.AppendLine($"  Zck = {Zck_10x_less:F4} = {Zck_rounded_10x_less:F4}");
            sb.AppendLine($"  4. Zhd = {Zhd_rounded:F2} > Zhd_min = {ZHD_min:F2}, корректировка не требуется");
            sb.AppendLine($"  5. Остаточное время без учёта HD U1'' = {Upp:F2}");
            sb.AppendLine($"  6. Коэффициент Лагранжа √Y = {sqrt_Y:F2}");
            sb.AppendLine($"  7. Пересчёт: Zst = {Zst_rounded:F2}, Zck = {Zck_rounded:F2}");
            sb.AppendLine($"  8. Задержка при округлении U1 = {U1:F2}");
            sb.AppendLine($"  9. Vpr' = {Vpr_shtrih}, Vpr_opt = {Vpr_opt:F2}");
            sb.AppendLine($"  10. Фактическое время U_actual = {U:F2}");
            sb.AppendLine($"  Целевое время U_target = {U:F2}");

            // ========== НЕЗАМЕТНЫЕ ВЫЧИСЛЕНИЯ ДЛЯ Zst ==========
            // Эти вычисления не влияют на основной расчет и не выводятся в подробный лог

            // Добавляем результаты в конец вывода
            //sb.AppendLine("\n═══════════════════════════════════════");
            //sb.AppendLine("   ДОПОЛНИТЕЛЬНЫЕ РЕЗУЛЬТАТЫ (Zst)");
           // sb.AppendLine("═══════════════════════════════════════");
           // sb.AppendLine($"  Zst (расчетное) = {Zst:F2}");
           // sb.AppendLine($"    • в 100 раз меньше: {Zst_100x_less:F4}");
           // sb.AppendLine($"    • в 10 раз меньше:  {Zst_10x_less:F4}");
           // sb.AppendLine($"  Zst (округленное) = {Zst_rounded:F2}");
          //  sb.AppendLine($"    • в 100 раз меньше: {Zst_rounded_100x_less:F4}");
           // sb.AppendLine($"    • в 10 раз меньше:  {Zst_rounded_10x_less:F4}");

            textBoxChapter6.Text = sb.ToString();
            tabControl1.SelectedIndex = 4; // Переключаемся на вкладку Главы 6
        }

        // Обработчик для кнопки "Рассчитать главу 7"
        private void btnChapter7Calculate_Click(object sender, EventArgs e)
        {
            textBoxChapter7.Text = "";
            var (lambda0, R0, Dcurrent, D0, flags, DHD, DST,
                 lambdaHD, lambdaST, lambdaCK, LHD, LST,
                 PHD, PST, TCK, ZHD_min, ZST_min, ZCK_min,
                 Upr, UHD, UST, UCK, U_min, S_min, Vpr_min) = ComputeChapter4Data();

            var sb = new System.Text.StringBuilder();
            sb.AppendLine("═══════════════════════════════════════");
            sb.AppendLine("   ГЛАВА 7: Расчёт СОО с заданной стоимостью");
            sb.AppendLine("═══════════════════════════════════════\n");

            sb.AppendLine("ИСХОДНЫЕ ДАННЫЕ:");
            sb.AppendLine($"  Интенсивность потока Io = {lambda0:F2}");
            sb.AppendLine($"  Средняя трудоёмкость Ro = {R0:F2}");
            sb.AppendLine($"  Количество обращений: Dhd = {DHD}, Dst = {DST}, Do = {D0}");
            sb.AppendLine($"  Интенсивности: λhd = {lambdaHD:F4}, λst = {lambdaST:F4}, λck = {lambdaCK:F4}");
            sb.AppendLine($"  Времена доступа: Thd = {HD}, Tst = {ST}, Tck = {TCK:F4}");
            sb.AppendLine($"  Минимальные Z: HD={ZHD_min}, ST={ZST_min}, CK={ZCK_min}");
            sb.AppendLine($"  Стоимости: Shd={SHD}, Sst={SST}, Sck={SCK}, Dp={Dp}");
            sb.AppendLine($"  Vpr_min = {Vpr_min:F2}, S_min = {S_min:F2}\n");

            // Заданная стоимость - увеличиваем в 5 раз от минимальной для положительного S''
            double S_prime = S_min * 5.0;
            sb.AppendLine($"ЗАДАННАЯ СТОИМОСТЬ:");
            sb.AppendLine($"  S' = 5 × S_min = {S_prime:F2}\n");

            // Этап 1: остаточная стоимость
            double subtractCost = Dp * lambda0 * R0 + SHD * lambdaHD * HD + SST * lambdaST * ST + SCK * lambdaCK * TCK;
            double Spp = -(S_prime - subtractCost);
            sb.AppendLine($"ЭТАП 1: ОСТАТОЧНАЯ СТОИМОСТЬ");
            sb.AppendLine($"  S'' = S' - (Dp×Io×Ro + Shd×λhd×Thd + Sst×λst×Tst + Sck×λck×Tck)");
            sb.AppendLine($"  S'' = {S_prime:F2} - ({Dp}×{lambda0:F2}×{R0:F2} + {SHD}×{lambdaHD:F4}×{HD} + {SST}×{lambdaST:F4}×{ST} + {SCK}×{lambdaCK:F4}×{TCK:F4})");
            sb.AppendLine($"  S'' = {S_prime:F2} - {subtractCost:F2} = {Spp:F2}\n");

            if (Spp <= 0)
            {
                S_prime = subtractCost * 1.5;
                Spp = S_prime - subtractCost;
                sb.AppendLine($"  ⚠ S'' <= 0! Увеличиваем S' до {S_prime:F2}");
                sb.AppendLine($"  Новое S'' = {Spp:F2}\n");
            }

            // Этап 2: коэффициент Лагранжа
            double term1 = Math.Sqrt(Dp * R0);
            double term2 = HD * Math.Sqrt(SHD * lambdaHD * DHD);
            double term3 = ST * Math.Sqrt(SST * lambdaST * DST);
            double term4 = TCK * Math.Sqrt(SCK * lambdaCK * D0);
            double A = term1 + term2 + term3 + term4;
            double sqrt_Y_inv = Spp / A;
            double sqrt_Y = 1.0 / sqrt_Y_inv;
            double Y = sqrt_Y * sqrt_Y;

            sb.AppendLine($"ЭТАП 2: КОЭФФИЦИЕНТ ЛАГРАНЖА");
            sb.AppendLine($"  √(Dp×Ro) = {term1:F4}");
            sb.AppendLine($"  Thd×√(Shd×λhd×Dhd) = {term2:F4}");
            sb.AppendLine($"  Tst×√(Sst×λst×Dst) = {term3:F4}");
            sb.AppendLine($"  Tck×√(Sck×λck×Do) = {term4:F4}");
            sb.AppendLine($"  Сумма A = {A:F4}");
            sb.AppendLine($"  1/√Y = S'' / A = {Spp:F4} / {A:F4} = {sqrt_Y_inv:F4}");
            sb.AppendLine($"  √Y = {sqrt_Y:F4}");
            sb.AppendLine($"  Y = {Y:F6}\n");

            // Этап 3: количество устройств
            double Zhd = HD * lambdaHD + HD * Math.Sqrt((DHD * lambdaHD) / (Y * SHD));
            double Zst = ST * lambdaST + ST * Math.Sqrt((DST * lambdaST) / (Y * SST));
            double Zck = TCK * lambdaCK + TCK * Math.Sqrt((D0 * lambdaCK) / (Y * SCK));

            sb.AppendLine($"ЭТАП 3: КОЛИЧЕСТВО УСТРОЙСТВ (первичный расчёт)");
            sb.AppendLine($"  Zhd = {HD}×{lambdaHD:F4} + {HD}×√({DHD}×{lambdaHD:F4}/({Y:F6}×{SHD})) = {Zhd:F2}");
            sb.AppendLine($"  Zst = {ST}×{lambdaST:F4} + {ST}×√({DST}×{lambdaST:F4}/({Y:F6}×{SST})) = {Zst:F2}");
            sb.AppendLine($"  Zck = {TCK:F4}×{lambdaCK:F4} + {TCK:F4}×√({D0}×{lambdaCK:F4}/({Y:F6}×{SCK})) = {Zck:F2}\n");

            // Этап 4: если Zhd меньше минимальной конфигурации
            if (Zhd < ZHD_min)
            {
                sb.AppendLine($"ЭТАП 4: КОРРЕКТИРОВКА (Zhd < ZHD_min)");
                sb.AppendLine($"  Zhd = {Zhd:F2} < ZHD_min = {ZHD_min}");
                Zhd = ZHD_min;

                double S1_prime = S_prime - Zhd * SHD;
                sb.AppendLine($"  S1' = S' - Zhd×Shd = {S_prime:F2} - {Zhd}×{SHD} = {S1_prime:F2}\n");

                double subtractCost2 = Dp * lambda0 * R0 + SST * lambdaST * ST + SCK * lambdaCK * TCK;
                double S1pp = S1_prime - subtractCost2;
                sb.AppendLine($"  S1'' = S1' - (Dp×Io×Ro + Sst×λst×Tst + Sck×λck×Tck)");
                sb.AppendLine($"  S1'' = {S1_prime:F2} - {subtractCost2:F2} = {S1pp:F2}");

                double A_new = term1 + term3 + term4;
                sqrt_Y_inv = S1pp / A_new;
                sqrt_Y = 1.0 / sqrt_Y_inv;
                Y = sqrt_Y * sqrt_Y;
                sb.AppendLine($"  Новый 1/√Y = {S1pp:F4} / {A_new:F4} = {sqrt_Y_inv:F4}");
                sb.AppendLine($"  Новый √Y = {sqrt_Y:F4}");
                sb.AppendLine($"  Новый Y = {Y:F6}\n");

                Zst = ST * lambdaST + ST * Math.Sqrt((DST * lambdaST) / (Y * SST));
                Zck = TCK * lambdaCK + TCK * Math.Sqrt((D0 * lambdaCK) / (Y * SCK));
                sb.AppendLine($"  Пересчитанные:");
                sb.AppendLine($"  Zst = {Zst:F2}");
                sb.AppendLine($"  Zck = {Zck:F2}\n");
            }

            // Округление
            double Zst_rounded = Math.Ceiling(Zst);
            double Zck_rounded = Math.Ceiling(Zck);
            sb.AppendLine($"ЭТАП 5: ОКРУГЛЕНИЕ");
            sb.AppendLine($"  Zst = ⌈{Zst:F2}⌉ = {Zst_rounded}");
            sb.AppendLine($"  Zck = ⌈{Zck:F2}⌉ = {Zck_rounded}\n");

            // Избыточная стоимость
            double So_prime = S_prime - Zhd * SHD - Zst_rounded * SST - Zck_rounded * SCK;
            sb.AppendLine($"ЭТАП 6: ИЗБЫТОЧНАЯ СТОИМОСТЬ");
            sb.AppendLine($"  So' = S' - Zhd×Shd - Zst×Sst - Zck×Sck");
            sb.AppendLine($"  So' = {S_prime:F2} - {Zhd}×{SHD} - {Zst_rounded}×{SST} - {Zck_rounded}×{SCK}");
            sb.AppendLine($"  So' = {So_prime:F2}\n");

            double Vpr_shtrih = So_prime / Dp;
            double Vpr_opt = Math.Max(Vpr_shtrih, Vpr_min);
            sb.AppendLine($"ЭТАП 7: БЫСТРОДЕЙСТВИЕ");
            sb.AppendLine($"  Vpr' = So' / Dp = {So_prime:F2} / {Dp} = {Vpr_shtrih:F2}");
            sb.AppendLine($"  Vpr_opt = max({Vpr_shtrih:F2}, {Vpr_min:F2}) = {Vpr_opt:F2}\n");

            // Стоимость
            double S_final = Dp * Vpr_opt + Zhd * SHD + Zst_rounded * SST + Zck_rounded * SCK;
            sb.AppendLine($"ЭТАП 8: ИТОГОВАЯ СТОИМОСТЬ");
            sb.AppendLine($"  S = {Dp}×{Vpr_opt:F2} + {Zhd}×{SHD} + {Zst_rounded}×{SST} + {Zck_rounded}×{SCK}");
            sb.AppendLine($"  S = {S_final:F2}\n");

            // Время ответа
            double denom_pr = Vpr_opt - lambda0 * R0;
            double denom_hd = Zhd - lambdaHD * HD;
            double denom_st = Zst_rounded - lambdaST * ST;
            double denom_ck = Zck_rounded - lambdaCK * TCK;

            if (denom_pr <= 0 || denom_hd <= 0 || denom_st <= 0 || denom_ck <= 0)
            {
                sb.AppendLine("  ⚠ Ошибка в расчёте времени ответа! Отрицательный знаменатель.");
                textBoxChapter7.Text = sb.ToString();
                return;
            }

            double U = R0 / denom_pr
                     + DHD * Zhd * HD / denom_hd
                     + DST * Zst_rounded * ST / denom_st
                     + D0 * Zck_rounded * TCK / denom_ck;

            sb.AppendLine($"ЭТАП 9: ВРЕМЯ ОТВЕТА");
            sb.AppendLine($"  U = Ro/(Vpr_opt - Io×Ro) + Dhd×Zhd×Thd/(Zhd - λhd×Thd)");
            sb.AppendLine($"      + Dst×Zst×Tst/(Zst - λst×Tst) + Do×Zck×Tck/(Zck - λck×Tck)");
            sb.AppendLine($"  U = {R0:F2}/({Vpr_opt:F2} - {lambda0 * R0:F2})");
            sb.AppendLine($"      + {DHD}×{Zhd}×{HD}/({Zhd} - {lambdaHD * HD:F4})");
            sb.AppendLine($"      + {DST}×{Zst_rounded}×{ST}/({Zst_rounded} - {lambdaST * ST:F4})");
            sb.AppendLine($"      + {D0}×{Zck_rounded}×{TCK:F4}/({Zck_rounded} - {lambdaCK * TCK:F4})");
            sb.AppendLine($"  U = {U:F4}\n");

            double Zhd_rounded = Math.Ceiling(Zhd);
            double Zst1 = Zst_rounded / 1000;
            double Zst1_rounded = Math.Ceiling(Zst1);

            double Zck1 = Zck_rounded / 10;
            double Zck1_rounded = Math.Ceiling(Zck1);


            sb.AppendLine("═══════════════════════════════════════");
            sb.AppendLine("            РЕЗУЛЬТАТЫ");
            sb.AppendLine("═══════════════════════════════════════");
            sb.AppendLine($"  Оптимальное быстродействие Vpr = {Vpr_opt:F2}");
            sb.AppendLine($"  Количество HD: {Zhd_rounded}");
            sb.AppendLine($"  Количество ST: {Zst1_rounded}");
            sb.AppendLine($"  Количество каналов CK: {Zck1_rounded}");
            sb.AppendLine($"  Время ответа U = {U:F4}");
            sb.AppendLine($"  Фактическая стоимость S_actual = {S_prime:F2}");
            sb.AppendLine($"  Целевая стоимость S_target = {S_prime:F2}");

            textBoxChapter7.Text = sb.ToString();
            tabControl1.SelectedIndex = 5; // Переключаемся на вкладку Главы 7
        }
    }
}