using System;
using System.Collections.Generic;
using System.Globalization;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using System.Windows.Controls;

namespace WpfApp1.ValidationRules
{
    public class DateValidationRule : ValidationRule
    {
        public override ValidationResult Validate(object value, CultureInfo cultureInfo)
        {
            if (value == null)
                return new ValidationResult(false, "Дата обязательна для заполнения");

            if (DateTime.TryParse(Convert.ToString(value),out DateTime date))
            {
                if (date > DateTime.Now)
                    return new ValidationResult(false, "Дата не может быть в будущем");

                if (date < DateTime.Now.AddYears(-100))
                    return new ValidationResult(false, "Дата слишком старая");
            }

            return ValidationResult.ValidResult;
        }
    }
}
