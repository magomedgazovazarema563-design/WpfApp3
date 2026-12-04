using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using System.Windows;
using System.Windows.Controls;
using System.Windows.Data;
using System.Windows.Documents;
using System.Windows.Input;
using System.Windows.Media;
using System.Windows.Media.Imaging;
using System.Windows.Navigation;
using System.Windows.Shapes;

namespace WpfApp3
{
    /// <summary>
    /// Логика взаимодействия для MainWindow.xaml
    /// </summary>
    public partial class MainWindow : Window
    {
        public MainWindow()
        {
            InitializeComponent();
        }

        private void btnCalculate_Click(object sender, RoutedEventArgs e)
        {
            try
            {
                // Считываем количество голов (целые числа)
                int x = int.Parse(txtMatch1.Text);
                int y = int.Parse(txtMatch2.Text);
                int z = int.Parse(txtMatch3.Text);

                // Проверка на отрицательные значения
                if (x < 0 || y < 0 || z < 0)
                {
                    MessageBox.Show("Введите неотрицательные значения голов!");
                    return;
                }

                // Считаем общее количество голов
                int S = x + y + z;
                string result = $"Общее количество голов: {S}\n";

                // Проверка условия прогресса
                if (z > x)
                {
                    result += "Прогресс";
                }
                else
                {
                    // Проверка деления на ноль
                    if (z == 0)
                    {
                        MessageBox.Show(
                            "Невозможно вычислить K: z равно нулю!");
                        return;
                    }

                    double K = (double)(x + y) / z;
                    result += $"Коэффициент K = {K:F2}";
                }

                txtResult.Text = result;
            }
            catch (FormatException)
            {
                MessageBox.Show(
                    "Введите корректные числовые значения!");
            }
        }

        private void btnExit_Click(object sender, RoutedEventArgs e)
        {
            this.Close();
        }

        private void btnClear_Click(object sender, RoutedEventArgs e)
        {
            {
               
                txtMatch1.Clear();
                txtMatch2.Clear();
                txtMatch3.Clear();

                
                txtResult.Text = string.Empty; 
                txtMatch1.Focus();
            }
        }
    }
}
