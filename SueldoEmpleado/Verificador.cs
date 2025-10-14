using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace SueldoEmpleado
{
    internal static class VerifyData
    {
        private static bool VerifyString(string texto)
        {

            if (string.IsNullOrWhiteSpace(texto))
            {
                return false;
            }
            foreach (char c in texto)
            {
                if (!char.IsLetter(c) && c != ' ')
                {
                    return false;
                }
            }
            return true;
        }

        private static bool VerifyIntegerNumber(string texto)
        {
            if (int.TryParse(texto, out int numero))
            {
                return numero >= 0;
            }
            return false;
        }
        private static bool VerifyDecimalNumber(string texto) {
            if (decimal.TryParse(texto, out decimal numero))
            {
                return numero >= 0;
            }
            return false;

        }

        public static bool VerifyTextInput(string employeeName, string employeeNumber, string daysWorked, string dailyWage) {
            return VerifyString(employeeName) && VerifyIntegerNumber(employeeNumber) && VerifyIntegerNumber(daysWorked) && VerifyDecimalNumber(dailyWage);
        }
    }
}
