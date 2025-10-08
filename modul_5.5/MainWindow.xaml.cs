using System;
using System.Windows;

namespace WpfCalculator
{
    public partial class MainWindow : Window
    {
        private double _firstNumber = 0;
        private string _operation = "";
        private bool _isNewEntry = true;

        public MainWindow()
        {
            InitializeComponent();
        }

        private void Button_Click(object sender, RoutedEventArgs e)
        {
            string value = (string)((System.Windows.Controls.Button)sender).Content;

            if (_isNewEntry)
            {
                txtDisplay.Text = "";
                _isNewEntry = false;
            }

            if (value == "." && txtDisplay.Text.Contains("."))
                return;

            txtDisplay.Text += value;
        }

        private void Operator_Click(object sender, RoutedEventArgs e)
        {
            _firstNumber = double.Parse(txtDisplay.Text);
            _operation = (string)((System.Windows.Controls.Button)sender).Content;
            _isNewEntry = true;
        }

        private void Equals_Click(object sender, RoutedEventArgs e)
        {
            double secondNumber = double.Parse(txtDisplay.Text);
            double result = 0;

            switch (_operation)
            {
                case "+": result = _firstNumber + secondNumber; break;
                case "-": result = _firstNumber - secondNumber; break;
                case "*": result = _firstNumber * secondNumber; break;
                case "/":
                    if (secondNumber == 0)
                    {
                        MessageBox.Show("Деление на ноль невозможно!");
                        return;
                    }
                    result = _firstNumber / secondNumber;
                    break;
            }

            txtDisplay.Text = result.ToString();
            _isNewEntry = true;
        }

        private void Clear_Click(object sender, RoutedEventArgs e)
        {
            txtDisplay.Text = "";
            _firstNumber = 0;
            _operation = "";
            _isNewEntry = true;
        }
    }
}