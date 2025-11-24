using System;
using System.Collections.Generic;
using System.ComponentModel;
using System.Data;
using System.Drawing;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using System.Windows.Forms;

namespace kpp10_dod12
{
    public partial class Form1 : Form
    {
        // === Глобальні змінні ===
        int N = 3;

        // Масиви
        public double[,] Ja;    // Матриця Якобі
        public double[] X0;     // Вектор початкових умов

        // Робочі змінні для обчислень
        public double[] F;      // Вектор функцій
        public double[] Dx;     // Вектор поправки
        public double[] Fp;     // Для похідних

        // Змінні для LU-розкладу
        public double[,] LU;    // LU-матриця
        public int[] Perm;      // Вектор перестановок

        public Form1()
        {
            InitializeComponent();
            SetupGrids((int)numN.Value);

            // Тестові дані (N=3)
            if (dgvX0.RowCount >= 3)
            {
                dgvX0.Rows[0].Cells[0].Value = "0,75";
                dgvX0.Rows[1].Cells[0].Value = "1,5";
                dgvX0.Rows[2].Cells[0].Value = "4,0";
            }
        }

        private void numN_ValueChanged(object sender, EventArgs e)
        {
            SetupGrids((int)numN.Value);
        }

        private void SetupGrids(int n)
        {
            N = n;
            // Ініціалізація масивів (index 1..N)
            Ja = new double[N + 1, N + 1];
            LU = new double[N + 1, N + 1];
            X0 = new double[N + 1];
            F = new double[N + 1];
            Dx = new double[N + 1];
            Fp = new double[N + 1];
            Perm = new int[N + 1];

            // Таблиця вводу
            dgvX0.Rows.Clear();
            dgvX0.RowCount = N;

            // Таблиця результатів (2 стовпці: Standard, Modified)
            dgvResult.Rows.Clear();
            dgvResult.RowCount = N;
        }

        // === Система рівнянь ===
        public void FM(double[] X, ref double[] f)
        {
            if (N != 3) return;
            f[1] = X[1] + Math.Exp(X[1] - 1.0) + (X[2] + X[3]) * (X[2] + X[3]) - 27.0;
            f[2] = X[1] * Math.Exp(X[2] - 2.0) + X[3] * X[3] - 10.0;
            f[3] = X[3] + Math.Sin(X[2] - 2.0) + X[2] * X[2] - 7.0;
        }

        // === Матриця Якобі ===
        public double[,] Jacob(double[] X)
        {
            int i, j;
            FM(X, ref F);
            double h = 0.000001;

            for (j = 1; j <= N; j++)
            {
                double temp = X[j];
                X[j] = X[j] + h;
                FM(X, ref Fp);
                for (i = 1; i <= N; i++)
                {
                    Ja[i, j] = (Fp[i] - F[i]) / h;
                }
                X[j] = temp;
            }
            return Ja;
        }

        //МЕТОД ГАУСА (Для Стандартного Ньютона)
        public void GAUSS(double[,] matrix, double[] rightPart, ref double[] solution, int n)
        {
            double[,] a = (double[,])matrix.Clone();
            double[] b = (double[])rightPart.Clone();
            int i, j, k;

            for (k = 1; k < n; k++)
            {
                double maxVal = Math.Abs(a[k, k]);
                int maxIdx = k;
                for (i = k + 1; i <= n; i++)
                {
                    if (Math.Abs(a[i, k]) > maxVal) { maxVal = Math.Abs(a[i, k]); maxIdx = i; }
                }
                if (maxIdx != k)
                {
                    for (j = k; j <= n; j++) { double tmp = a[k, j]; a[k, j] = a[maxIdx, j]; a[maxIdx, j] = tmp; }
                    double tmpB = b[k]; b[k] = b[maxIdx]; b[maxIdx] = tmpB;
                }

                for (i = k + 1; i <= n; i++)
                {
                    double m = a[i, k] / a[k, k];
                    for (j = k; j <= n; j++) a[i, j] -= m * a[k, j];
                    b[i] -= m * b[k];
                }
            }
            solution[n] = b[n] / a[n, n];
            for (i = n - 1; i >= 1; i--)
            {
                double sum = 0;
                for (j = i + 1; j <= n; j++) sum += a[i, j] * solution[j];
                solution[i] = (b[i] - sum) / a[i, i];
            }
        }

        //LU-РОЗКЛАД (Для Модифікованого Ньютона)
        // Розкладає матрицю A на L та U (прямий хід винесено сюди)
        public void LU_Decompose(double[,] A, out double[,] LU_Matrix, out int[] P, int n)
        {
            LU_Matrix = (double[,])A.Clone();
            P = new int[n + 1];
            for (int i = 0; i <= n; i++) P[i] = i;

            int i_idx, j, k, imax;
            double maxA, ptr;

            for (k = 1; k <= n; k++)
            {
                // Пошук головного елемента
                maxA = 0.0;
                imax = k;
                for (i_idx = k; i_idx <= n; i_idx++)
                    if (Math.Abs(LU_Matrix[i_idx, k]) > maxA)
                    {
                        maxA = Math.Abs(LU_Matrix[i_idx, k]);
                        imax = i_idx;
                    }

                // Перестановка рядків
                if (imax != k)
                {
                    // У P
                    int j_tmp = P[k]; P[k] = P[imax]; P[imax] = j_tmp;
                    // У матриці
                    for (j = 1; j <= n; j++)
                    {
                        ptr = LU_Matrix[k, j];
                        LU_Matrix[k, j] = LU_Matrix[imax, j];
                        LU_Matrix[imax, j] = ptr;
                    }
                }

                // Декомпозиція
                for (i_idx = k + 1; i_idx <= n; i_idx++)
                {
                    LU_Matrix[i_idx, k] /= LU_Matrix[k, k];
                    for (j = k + 1; j <= n; j++)
                        LU_Matrix[i_idx, j] -= LU_Matrix[i_idx, k] * LU_Matrix[k, j];
                }
            }
        }

        //LU-Solve (Розв'язок системи з готового розкладу)
        public void LU_Solve(double[,] LU_Matrix, int[] P, double[] B, ref double[] X, int n)
        {
            // Forward substitution (Ly = Pb)
            for (int i = 1; i <= n; i++)
            {
                X[i] = B[P[i]];
                for (int j = 1; j < i; j++)
                    X[i] -= LU_Matrix[i, j] * X[j];
            }

            // Backward substitution (Ux = y)
            for (int i = n; i >= 1; i--)
            {
                for (int j = i + 1; j <= n; j++)
                    X[i] -= LU_Matrix[i, j] * X[j];
                X[i] /= LU_Matrix[i, i];
            }
        }

        //Обробка кнопки
        private void btnSolve_Click(object sender, EventArgs e)
        {
            if (N != 3) { MessageBox.Show("Тільки для N=3"); return; }

            try
            {
                double Eps = Convert.ToDouble(txtEps.Text);
                int KMax = Convert.ToInt32(txtKMax.Text);

                // Зчитування X0
                for (int i = 0; i < N; i++)
                {
                    if (dgvX0.Rows[i].Cells[0].Value == null) throw new Exception("Введіть X0");
                    X0[i + 1] = Convert.ToDouble(dgvX0.Rows[i].Cells[0].Value);
                }

                //СТАНДАРТНИЙ МЕТОД НЬЮТОНА
                double[] X_Std = new double[N + 1];
                Array.Copy(X0, X_Std, N + 1);
                int iterStd = 0;
                bool convStd = false;

                for (int k = 1; k <= KMax; k++)
                {
                    FM(X_Std, ref F);
                    Ja = Jacob(X_Std);      //Обчислення Ja на кожній ітерації
                    GAUSS(Ja, F, ref Dx, N);

                    double dxmax = 0.0;
                    for (int i = 1; i <= N; i++)
                    {
                        X_Std[i] -= Dx[i];
                        if (Math.Abs(Dx[i]) > dxmax) dxmax = Math.Abs(Dx[i]);
                    }

                    if (dxmax <= Eps)
                    {
                        iterStd = k;
                        convStd = true;
                        break;
                    }
                }

                // --- 2. МОДИФІКОВАНИЙ МЕТОД (Ньютона-Рафсона з LU) ---
                // Завдання: обчислити Ja лише один раз для X0
                double[] X_Mod = new double[N + 1];
                Array.Copy(X0, X_Mod, N + 1);
                int iterMod = 0;
                bool convMod = false;

                // КРОК 1: Обчислення матриці Ja один раз
                double[,] Ja_Static = Jacob(X0);

                // КРОК 2: LU-розклад (Прямий хід) один раз
                LU_Decompose(Ja_Static, out LU, out Perm, N);

                // КРОК 3: Цикл (тільки розв'язок)
                for (int k = 1; k <= KMax; k++)
                {
                    FM(X_Mod, ref F);

                    // Розв'язуємо систему Ja(X0) * Dx = F(Xk) використовуючи готовий LU
                    LU_Solve(LU, Perm, F, ref Dx, N);

                    double dxmax = 0.0;
                    for (int i = 1; i <= N; i++)
                    {
                        X_Mod[i] -= Dx[i];
                        if (Math.Abs(Dx[i]) > dxmax) dxmax = Math.Abs(Dx[i]);
                    }

                    if (dxmax <= Eps)
                    {
                        iterMod = k;
                        convMod = true;
                        break;
                    }
                }

                // --- Виведення результатів ---
                txtIterStd.Text = convStd ? iterStd.ToString() : ">" + KMax;
                txtIterMod.Text = convMod ? iterMod.ToString() : ">" + KMax;

                for (int i = 0; i < N; i++)
                {
                    // Стовпець 0 - Стандартний
                    dgvResult.Rows[i].Cells[0].Value = X_Std[i + 1].ToString("F8");
                    // Стовпець 1 - Модифікований
                    dgvResult.Rows[i].Cells[1].Value = X_Mod[i + 1].ToString("F8");
                }

                if (!convMod) MessageBox.Show("Модифікований метод не зійшовся за KMax ітерацій (це нормально, він збігається повільніше).");

            }
            catch (Exception ex)
            {
                MessageBox.Show("Помилка: " + ex.Message);
            }
        }

        private void btnClear_Click(object sender, EventArgs e)
        {
            dgvX0.Rows.Clear(); dgvX0.RowCount = N;
            dgvResult.Rows.Clear(); dgvResult.RowCount = N;
            txtIterStd.Text = "";
            txtIterMod.Text = "";
            txtEps.Text = "1e-6";
            txtKMax.Text = "50";
        }

        private void btnExit_Click(object sender, EventArgs e)
        {
            Application.Exit();
        }
    }
}
