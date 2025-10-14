using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace SueldoEmpleado
{
    internal static class CalculateWage
    {
        public static decimal CalculateTotalWage(EmployeeModel employee )
        { 
            return employee.DaysWorked * Convert.ToDecimal(employee.DailyWage);
        }
    }
}
