using System;
using System.Windows;
using System.Windows.Controls;
using System.Windows.Input;
using System.Windows.Media;

namespace OOP_9
{
    /// <summary>
    /// Interaction logic for MainWindow.xaml
    /// </summary>
    public partial class MainWindow : Window
    {
        private Random random = new Random();

        public MainWindow()
        {
            InitializeComponent();
        }

        private void Window_MouseDown(object sender, MouseButtonEventArgs e)
        {
            // Получаем позицию курсора относительно окна
            Point clickPosition = e.GetPosition(this);

            // Определяем, в какой половине окна был щелчок
            if (clickPosition.X < this.ActualWidth / 2)
            {
                // Левая половина - создаем кнопку
                CreateButton(clickPosition);
            }
            else
            {
                // Правая половина - создаем поле ввода
                CreateTextBox(clickPosition);
            }
        }

        private void CreateButton(Point position)
        {
            Button button = new Button();

            // Настройка внешнего вида кнопки
            button.Content = $"Кнопка {DateTime.Now:HH:mm:ss}";
            button.Width = 100;
            button.Height = 30;
            button.Background = Brushes.LightBlue;
            button.Foreground = Brushes.Black;
            button.FontSize = 12;

            // Устанавливаем позицию левого верхнего угла элемента
            Canvas.SetLeft(button, position.X);
            Canvas.SetTop(button, position.Y);

            // Добавляем обработчик нажатия кнопки
            button.Click += Button_Click;

            // Добавляем возможность удаления элемента по правому клику
            button.MouseRightButtonDown += Element_MouseRightButtonDown;

            // Добавляем кнопку на Canvas
            MainCanvas.Children.Add(button);
        }

        private void CreateTextBox(Point position)
        {
            TextBox textBox = new TextBox();

            // Настройка внешнего вида поля ввода
            textBox.Width = 120;
            textBox.Height = 25;
            textBox.Background = Brushes.White;
            textBox.Foreground = Brushes.Black;
            textBox.FontSize = 12;
            textBox.Text = $"Поле {DateTime.Now:HH:mm:ss}";
            textBox.BorderBrush = Brushes.Black;
            textBox.BorderThickness = new Thickness(1);

            // Устанавливаем позицию левого верхнего угла элемента
            Canvas.SetLeft(textBox, position.X);
            Canvas.SetTop(textBox, position.Y);

            // Добавляем возможность удаления элемента по правому клику
            textBox.MouseRightButtonDown += Element_MouseRightButtonDown;

            // Добавляем поле ввода на Canvas
            MainCanvas.Children.Add(textBox);
        }

        private void Button_Click(object sender, RoutedEventArgs e)
        {
            Button clickedButton = sender as Button;
            if (clickedButton != null)
            {
                MessageBox.Show($"Вы нажали на: {clickedButton.Content}", "Информация");
            }
        }

        private void Element_MouseRightButtonDown(object sender, MouseButtonEventArgs e)
        {
            // Удаляем элемент при правом клике
            UIElement element = sender as UIElement;
            if (element != null)
            {
                MainCanvas.Children.Remove(element);
            }
            e.Handled = true;
        }
    }
}