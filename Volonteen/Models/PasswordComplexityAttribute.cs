using System.ComponentModel.DataAnnotations;
using System.Text.RegularExpressions;
using System.Linq;

public class PasswordComplexityAttribute : ValidationAttribute
{
    protected override ValidationResult? IsValid(object? value, ValidationContext validationContext)
    {
        var password = value as string;
        if (string.IsNullOrEmpty(password))
            return new ValidationResult("Пароль обов'язковий");

        if (password.Length < 8)
            return new ValidationResult("Пароль має містити щонайменше 8 символів");

        if (!Regex.IsMatch(password, @"\d"))
            return new ValidationResult("Пароль повинен містити хоча б одну цифру");

        if (!Regex.IsMatch(password, @"[A-Z]"))
            return new ValidationResult("Пароль повинен містити принаймні одну велику літеру");

        if (!Regex.IsMatch(password, @"[a-z]"))
            return new ValidationResult("Пароль повинен містити принаймні одну малу літеру");

        bool hasUniqueChar = password.GroupBy(c => c).Any(g => g.Count() == 1);

        if (!hasUniqueChar)
            return new ValidationResult("Пароль повинен містити принаймні один унікальний символ");


        return ValidationResult.Success;
    }
}
