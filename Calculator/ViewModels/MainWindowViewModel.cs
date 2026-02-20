using CommunityToolkit.Mvvm.ComponentModel;
using CommunityToolkit.Mvvm.Input;
using System;
using System.Globalization;
using CommunityToolkit.Mvvm.ComponentModel;
using CommunityToolkit.Mvvm.Input;
namespace Calculator.ViewModels
{
    public partial class MainWindowViewModel : ObservableObject
    {
        [ObservableProperty] private string displayText = "0";
        [ObservableProperty] private string history = "";

        private double? _firstNumber;
        private string? _operation;
        private bool _isNewNumber = true;
        private bool _hasError;

        public MainWindowViewModel()
        {
            DisplayText = "0";
        }

        [RelayCommand]
        private void Number(string number)
        {
            if (_hasError) Clear();

            if (_isNewNumber || DisplayText == "0")
            {
                DisplayText = number;
                _isNewNumber = false;
            }
            else
            {
                if (number == "." && DisplayText.Contains('.')) return;
                DisplayText += number;
            }
        }

        [RelayCommand]
        private void Dot()
        {
            if (_hasError) return;

            if (!_isNewNumber && !DisplayText.Contains('.'))
                DisplayText += ".";
            else if (_isNewNumber)
            {
                DisplayText = "0.";
                _isNewNumber = false;
            }
        }

        [RelayCommand]
        private void Operation(string op)
        {
            if (_hasError) return;

            if (_firstNumber == null)
            {
                _firstNumber = double.TryParse(DisplayText, out var num) ? num : 0;
            }
            else if (!_isNewNumber)
            {
                Equals();
            }

            _operation = op;
            _isNewNumber = true;
            History = $"{_firstNumber} {_operation}";
        }

        [RelayCommand]
        private void Equals()
        {
            if (_hasError || _firstNumber == null || _operation == null) return;

            if (!double.TryParse(DisplayText, out var secondNumber))
            {
                DisplayText = "Ошибка";
                _hasError = true;
                return;
            }

            double result = 0;

            try
            {
                result = _operation switch
                {
                    "+" => _firstNumber.Value + secondNumber,
                    "-" => _firstNumber.Value - secondNumber,
                    "*" => _firstNumber.Value * secondNumber,
                    "/" => secondNumber == 0 ? throw new DivideByZeroException() : _firstNumber.Value / secondNumber,
                    _ => result
                };

                DisplayText = result.ToString(CultureInfo.InvariantCulture);
                History = $"{_firstNumber} {_operation} {secondNumber} =";
                _firstNumber = result;
                _isNewNumber = true;
            }
            catch
            {
                DisplayText = "Ошибка";
                _hasError = true;
            }
        }

        [RelayCommand]
        private void Unary(string operation)
        {
            if (_hasError) return;

            if (!double.TryParse(DisplayText, out var value))
            {
                DisplayText = "Ошибка";
                _hasError = true;
                return;
            }

            double result;

            try
            {
                result = operation switch
                {
                    "sqrt" => Math.Sqrt(value),
                    "pow2" => value * value,
                    "log" => Math.Log10(value),
                    "sin" => Math.Sin(value * Math.PI / 180.0),
                    "ctg" => 1 / Math.Tan(value * Math.PI / 180.0),
                    _ => value
                };

                DisplayText = result.ToString(CultureInfo.InvariantCulture);
                History = $"{operation}({value}) =";
                _firstNumber = result;
                _isNewNumber = true;
            }
            catch
            {
                DisplayText = "Ошибка";
                _hasError = true;
            }
        }

        [RelayCommand]
        private void Percent()
        {
            if (_hasError || _firstNumber == null) return;

            if (double.TryParse(DisplayText, out var val))
            {
                DisplayText = (_firstNumber.Value * val / 100.0).ToString(CultureInfo.InvariantCulture);
                _isNewNumber = true;
            }
        }

        [RelayCommand]
        private void Negate()
        {
            if (_hasError) return;

            if (DisplayText == "0") return;

            if (DisplayText.StartsWith("-"))
                DisplayText = DisplayText[1..];
            else
                DisplayText = "-" + DisplayText;
        }

        [RelayCommand]
        private void Clear()
        {
            DisplayText = "0";
            History = "";
            _firstNumber = null;
            _operation = null;
            _isNewNumber = true;
            _hasError = false;
        }
    }
}
