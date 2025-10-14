using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace SueldoEmpleado
{
    internal class EmployeeModel
    {

        // Atributos
        public string EmployeeName { get; set; }
        public int DaysWorked { get; set; }
        public decimal DailyWage { get; set; }
        public int EmployeeNumber { get; set; }
        public decimal TotalSalary { get; set; }

        // Constructor
        public EmployeeModel(string EmployeeName, int DaysWorked, decimal DailyWage, int EmployeeNumber)
        { 
            this.EmployeeName = EmployeeName;
            this.DaysWorked = DaysWorked;
            this.DailyWage = DailyWage;
            this.EmployeeNumber = EmployeeNumber;
        }

    }
}
