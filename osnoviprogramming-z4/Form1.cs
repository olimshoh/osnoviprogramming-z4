using System;
using System.Windows.Forms;

namespace ArrayProcessing
{
    public partial class Form1 : Form
    {
        public Form1()
        {
            InitializeComponent();
        }

        private void BtnCompute_Click(object sender, EventArgs e)
        {
            // Получаем введённую строку
            string input = txtInput.Text.Trim();

            // Если ничего не введено – сообщаем об ошибке
            if (string.IsNullOrEmpty(input))
            {
                MessageBox.Show("Введите значения массива.", "Ошибка");
                return;
            }

            // Разделяем строку по пробелам и запятым
            string[] parts = input.Split(new char[] { ' ', ',' }, StringSplitOptions.RemoveEmptyEntries);

            // Проверяем, что элементов не меньше 3
            if (parts.Length < 3)
            {
                MessageBox.Show("Должно быть не меньше 3 чисел.", "Ошибка");
                return;
            }

            // Создаём массив A нужного размера
            int n = parts.Length;
            int[] A = new int[n];

            // Заполняем массив A, проверяя, что все числа целые и ненулевые
            for (int i = 0; i < n; i++)
            {
                if (!int.TryParse(parts[i], out A[i]))
                {
                    MessageBox.Show("Ошибка в числе: " + parts[i], "Ошибка");
                    return;
                }
                if (A[i] == 0)
                {
                    MessageBox.Show("Все числа должны быть ненулевыми.", "Ошибка");
                    return;
                }
            }

            // Вычисляем массив B (его размер = n - 2)
            double[] B = new double[n - 2];
            for (int i = 0; i < n - 2; i++)
            {
                // Числитель: a_i + a_{i+1}^2 + a_{i+2}^2
                double chislitel = A[i] + (A[i + 1] * A[i + 1]) + (A[i + 2] * A[i + 2]);
                // Знаменатель: a_{i+1} * a_i
                double znamenatel = A[i + 1] * A[i];
                // Элемент B[i]
                B[i] = chislitel / znamenatel;
            }

            // Формируем строку для вывода (округляем до 2 знаков после запятой)
            string result = "";
            for (int i = 0; i < B.Length; i++)
            {
                result += B[i].ToString("F2") + "  ";
            }
            txtOutput.Text = result;
        }
    }
}