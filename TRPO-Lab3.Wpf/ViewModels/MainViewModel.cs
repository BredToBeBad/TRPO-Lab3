
using System;
using System.ComponentModel;
using System.Globalization;
using System.Windows;
using TRPO_Lab3.Lib;
using System.Windows;

namespace TRPO_Lab3.Wpf.ViewModels
{
    public class MainViewModel : INotifyPropertyChanged
    {
        private readonly CylinderCalculator calculator = new();

        private string radius = "2";
        private string height = "5";
        private string result = "87,96";
        private string errorMessage = "";

        public string Radius
        {
            get => radius;
            set
            {
                radius = value;
                OnPropertyChanged(nameof(Radius));
                Calculate();
            }
        }

        public string Height
        {
            get => height;
            set
            {
                height = value;
                OnPropertyChanged(nameof(Height));
                Calculate();
            }
        }

        public string Result
        {
            get => result;
            set
            {
                result = value;
                OnPropertyChanged(nameof(Result));
            }
        }

        public string ErrorMessage
        {
            get => errorMessage;
            set
            {
                errorMessage = value;
                OnPropertyChanged(nameof(ErrorMessage));
            }
        }

        private void Calculate()
        {
            bool radiusIsValid = double.TryParse(
                Radius,
                NumberStyles.Float,
                CultureInfo.CurrentCulture,
                out double r);

            bool heightIsValid = double.TryParse(
                Height,
                NumberStyles.Float,
                CultureInfo.CurrentCulture,
                out double h);

            if (!radiusIsValid || !heightIsValid)
            {
                ErrorMessage = "Введите числовые значения радиуса и высоты.";
                Result = "—";
                return;
            }

            if (r <= 0 || h <= 0)
            {
                ErrorMessage = "Радиус и высота должны быть больше нуля.";
                Result = "—";
                return;
            }

            try
            {
                double area = calculator.CalculateSurfaceArea(r, h);

                Result = area.ToString("F2", CultureInfo.CurrentCulture);
                ErrorMessage = "";
            }
            catch (ArgumentOutOfRangeException)
            {
                ErrorMessage = "Введены недопустимые значения.";
                Result = "—";
            }
        }

        public event PropertyChangedEventHandler? PropertyChanged;

        protected void OnPropertyChanged(string propertyName)
        {
            PropertyChanged?.Invoke(
                this,
                new PropertyChangedEventArgs(propertyName));
        }
    }
}
