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

namespace TK
{
    using System.Text.RegularExpressions;
    using System.Windows;
    using System.Windows.Input;

        public partial class MainWindow : Window
        {
            public MainWindow()
            {
                InitializeComponent();
            }

            /// <summary>
            /// Обработчик нажатия кнопки "Вычислить".
            /// Считывает расстояние и время, вычисляет скорость ветра
            /// в выбранных единицах и отображает результат.
            /// </summary>
            private void CalculateButton_Click(object sender, RoutedEventArgs e)
            {
                if (string.IsNullOrWhiteSpace(DistanceTextBox.Text) ||
                    string.IsNullOrWhiteSpace(TimeTextBox.Text))
                {
                    MessageBox.Show("Пожалуйста, заполните оба поля.",
                        "Ошибка ввода", MessageBoxButton.OK, MessageBoxImage.Warning);
                    return;
                }

                if (!uint.TryParse(DistanceTextBox.Text, out uint distance) ||
                    !uint.TryParse(TimeTextBox.Text, out uint time))
                {
                    MessageBox.Show("Введите натуральные числа в оба поля.",
                        "Ошибка ввода", MessageBoxButton.OK, MessageBoxImage.Warning);
                    return;
                }

                if (time == 0)
                {
                    MessageBox.Show("Время не может быть равно нулю.",
                        "Ошибка ввода", MessageBoxButton.OK, MessageBoxImage.Warning);
                    return;
                }

                bool useKmPerHour = KilometersPerHourRadioButton.IsChecked == true;
                double speed = WindSpeedService.Calculate(distance, time, useKmPerHour);

                string unit = useKmPerHour ? "км/ч" : "м/с";
                ResultTextBlock.Text = $"Скорость ветра: {speed:F2} {unit}";
            }

            /// <summary>
            /// Фильтрация ввода: разрешены только цифры (натуральные числа).
            /// Блокирует ввод любых нецифровых символов.
            /// </summary>
            private void NumbersOnly_PreviewTextInput(object sender, TextCompositionEventArgs e)
            {
                // Регулярное выражение допускает только цифры 0–9
                e.Handled = !Regex.IsMatch(e.Text, @"^\d+$");
            }

            /// <summary>
            /// Блокировка вставки нечислового текста через буфер обмена.
            /// </summary>
            private void NumbersOnly_Pasting(object sender, DataObjectPastingEventArgs e)
            {
                if (e.DataObject.GetDataPresent(typeof(string)))
                {
                    string text = (string)e.DataObject.GetData(typeof(string));
                    if (!Regex.IsMatch(text, @"^\d+$"))
                        e.CancelCommand();
                }
                else
                {
                    e.CancelCommand();
                }
            }
        }
    }
