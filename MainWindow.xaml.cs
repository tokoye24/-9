using System.Text;
using System.Windows;
using System.Windows.Controls;
using System.Windows.Data;
using System.Windows.Documents;
using System.Windows.Input;
using System.Windows.Media;
using System.Windows.Media.Imaging;
using System.Windows.Navigation;
using System.Windows.Shapes;

namespace Практическая_работа__9
{
    /// <summary>
    /// Interaction logic for MainWindow.xaml
    /// </summary>
    public partial class MainWindow : Window
    {
        public MainWindow()
        {
            InitializeComponent();
        }
        Random random = new Random();
        int maxRange, minRange;
        List<int> array = new List<int>();    
        /// <summary>
        /// Очистка полей
        /// </summary>
        /// <param name="sender"></param>
        /// <param name="e"></param>
        private void Clear_click(object sender, RoutedEventArgs e)
        {
            Array_lb.Items.Clear();
            Add_tb.Clear();
            MaxLimit_tb.Clear();
            MinLimit_tb.Clear();
            Answer_tb.Clear();
        }
        /// <summary>
        /// Информация о программе
        /// </summary>
        /// <param name="sender"></param>
        /// <param name="e"></param>
        private void Info_click(object sender, RoutedEventArgs e)
        {
            MessageBox.Show("Проверить, имеется ли в одномерном массиве хотя бы один\r\nэлемент, попадающий в интервал [а; b]\r\n Бадайкин Артём ИСП-31 6.11.2025");
        }
        /// <summary>
        /// Выход из программы
        /// </summary>
        /// <param name="sender"></param>
        /// <param name="e"></param>
        private void Exit_click(object sender, RoutedEventArgs e)
        {
            Close();
        }
        /// <summary>
        /// Генерация случайного массива
        /// </summary>
        /// <param name="sender"></param>
        /// <param name="e"></param>
        private void GenMas_click(object sender, RoutedEventArgs e)
        {
            Array_lb.Items.Clear();
            int length = random.Next(0, 100);
            for (int i = 0; i < length; i++)
            {
                array.Add(random.Next(0, 100));
                Array_lb.Items.Add(array[i]);
            }
        }
        /// <summary>
        /// Генерациия диапозона проверки значений
        /// </summary>
        /// <param name="sender"></param>
        /// <param name="e"></param>
        private void Range_click(object sender, RoutedEventArgs e)
        {
            int maxLim = 0;
            int minLim = 0;
            while (maxLim <= minLim || maxLim <= 0 || minLim < 0)
            {
                maxLim = random.Next(0, 100);
                minLim = random.Next(0, 100);
            }
            MaxLimit_tb.Text = maxLim.ToString();
            MinLimit_tb.Text = minLim.ToString(); 
        }
        /// <summary>
        /// Добавление элемента в массив
        /// </summary>
        /// <param name="sender"></param>
        /// <param name="e"></param>
        private void MasAdd_click(object sender, RoutedEventArgs e)
        {
            bool f = Int32.TryParse(Add_tb.Text, out int newEl);
            if (f == true)
            {
                array.Add(newEl);
                int kol = Array_lb.Items.Count;
                Array_lb.Items.Add(newEl);
                Add_tb.Clear();
            }
            else MessageBox.Show("Невозможно добавить значение");
        }
        /// <summary>
        /// Поиск элемента, соответствующего диапозону, в массиве
        /// </summary>
        /// <param name="sender"></param>
        /// <param name="e"></param>
        private void Search_click(object sender, RoutedEventArgs e)
        {
            Answer_tb.Clear();
            for (int i = 0; i < array.Count; i++)
            {
                if (array[i] >= minRange && array[i] <= maxRange)
                { 
                    Answer_tb.Text = "Найденный в диапозоне элемент  = " + array[i].ToString(); 
                    break;
                }
            }
            if (string.IsNullOrEmpty(Answer_tb.Text)) MessageBox.Show("Элемент, соответствующий диапозону, не найден");
        }
        /// <summary>
        /// Установка диаопзона проверки значений
        /// </summary>
        /// <param name="sender"></param>
        /// <param name="e"></param>
        private void SetRange_click(object sender, RoutedEventArgs e)
        {
            bool f1, f2;
            f1 = Int32.TryParse(MaxLimit_tb.Text, out int maxR);
            f2 = Int32.TryParse(MinLimit_tb.Text, out int minR);
            if (f1 == true && f2 == true)
            {
                if ((maxR > minR) && (maxR > 0) && (minR >= 0))
                {
                    maxRange = maxR;
                    minRange = minR;
                }
                else MessageBox.Show("Данные пределы не могут существовать");
            }
            else MessageBox.Show("Некорректные значения пределов");
        }
    }
}