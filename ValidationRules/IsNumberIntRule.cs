using System;
using System.Collections.Generic;
using System.Globalization;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using System.Windows.Controls;

namespace WpfApp1.ValidationRules
{
    public class IsNumberIntRule : ValidationRule
    {
        public override ValidationResult Validate(object value, CultureInfo cultureInfo)
        {
            var input = (value ?? "").ToString().Trim();

            if (string.IsNullOrEmpty(input))
                return new ValidationResult(false, "Поле не может быть пустым");

            if (!input.All(char.IsDigit))
                return new ValidationResult(false, "Поле должно содержать только цифры");

            if (!int.TryParse(input, out int result))
                return new ValidationResult(false, "Введите целое число");

            if (result < 0)
                return new ValidationResult(false, "Число должно быть положительным");

            return ValidationResult.ValidResult;
        }
    }
}
