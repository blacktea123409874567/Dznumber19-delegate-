using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace ДЗ__19
{
    public class DataValidator
    {
        private Func<string, bool>[] validators;
        private string[] validatorNames;
        private int validatorCount;

        public DataValidator(int maxValidators)
        {
            validators = new Func<string, bool>[maxValidators];
            validatorNames = new string[maxValidators];
            validatorCount = 0;
        }

        public void AddValidator(string name, Func<string, bool> validator)
        {
            if (validatorCount < validators.Length)
            {
                validators[validatorCount] = validator;
                validatorNames[validatorCount] = name;
                validatorCount++;
            }
            else
            {
                Console.WriteLine("Достигнуто максимальное количество валидаторов.");
            }
        }

        public void ValidateData(string data)
        {
            Console.WriteLine($"Проверка данных: '{data}'");
            bool allValid = true;

            for (int i = 0; i < validatorCount; i++)
            {
                bool isValid = validators[i](data);
                Console.WriteLine($"{validatorNames[i]}: {(isValid ? "V" : "X")}");
                if (!isValid)
                {
                    allValid = false;
                }
            }

            Console.WriteLine((allValid) ? "Данные валидны" : "Есть ошибки");
        }

        public static bool IsNotEmpty(string input)
        {
            return !string.IsNullOrEmpty(input);
        }

        public static bool HasMinLength(string input)
        {
            return input.Length > 3;
        }
    }
}
