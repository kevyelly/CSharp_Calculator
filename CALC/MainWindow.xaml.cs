using System;
using System.Windows;
using System.Windows.Controls;

namespace CALC
{
    public partial class MainWindow : Window
    {
        private string current = "0";
        private string _operator = "";
        private double first = 0;
        private bool isSymbolPressed = false;

        public MainWindow()
        {
            InitializeComponent();
        }

        private void numberClick(object sender, RoutedEventArgs e)
        {
            var button = sender as Button;
            string digit = button.Content.ToString();

            if (current == "0" || isSymbolPressed)
            {
                current = digit;
                isSymbolPressed = false;
            }
            else
            {
                current += digit;
            }
            Display.Text = current;
        }

        private void dotClick(object sender, RoutedEventArgs e)
        {
            if (!current.Contains("."))
            {
                current += ".";
                Display.Text = current;
            }
        }

        private void operatorClick(object sender, RoutedEventArgs e)
        {
            var button = sender as Button;
            _operator = button.Content.ToString();
            if (double.TryParse(current, out first))
            {
                isSymbolPressed = true;
            }
            else
            {
                Display.Text = "Error";
                current = "0";
            }
        }

        private void equalsClick(object sender, RoutedEventArgs e)
        {
            double secondOperand;
            if (!double.TryParse(current, out secondOperand))
            {
                Display.Text = "Error";
                current = "0";
                return;
            }

            double result = 0;
            bool error = false;

            try
            {
                switch (_operator)
                {
                    case "+":
                        result = first + secondOperand;
                        break;
                    case "−":
                        result = first - secondOperand;
                        break;
                    case "×":
                        result = first * secondOperand;
                        break;
                    case "÷":
                        if (secondOperand == 0)
                        {
                            error = true;
                        }
                        else
                        {
                            result = first / secondOperand;
                        }
                        break;
                    case "%":
                        if (secondOperand == 0)
                        {
                            error = true;
                        }
                        else
                        {
                            result = first % secondOperand;
                        }
                        break;
                    default:
                        Display.Text = current;
                        return;
                }
            }
            catch
            {
                error = true;
            }

            if (error)
            {
                Display.Text = "Error";
                current = "0";
            }
            else
            {
                Display.Text = result.ToString();
                current = result.ToString();
            }
            _operator = "";
            isSymbolPressed = false;
        }

        private void clearClick(object sender, RoutedEventArgs e)
        {
            current = "0";
            _operator = "";
            first = 0;
            isSymbolPressed = false;
            Display.Text = "0";
        }

        private void deleteClick(object sender, RoutedEventArgs e)
        {
            if (current.Length > 1)
            {
                current = current.Substring(0, current.Length - 1);
            }
            else
            {
                current = "0";
            }
            Display.Text = current;
        }

        private void changeText(object sender, TextChangedEventArgs e)
        {

        }
    }
}