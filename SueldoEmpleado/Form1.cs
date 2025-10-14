namespace SueldoEmpleado
{
    public partial class Form1 : Form
    {
        private EmployeeModel? _currentEmployee;
        public Form1()
        {
            InitializeComponent();
        }

        private void btnSave_Click(object sender, EventArgs e)
        {
            string employeeName = txtName.Text;
            string employeeNumberStr = txtEmployeeNumber.Text;
            string daysWorkedStr = txtDaysWorked.Text;
            string dailyWageStr = txtDailyWage.Text;

            if (VerifyData.VerifyTextInput(employeeName, employeeNumberStr, daysWorkedStr, dailyWageStr))
            {

                int employeeNumber = int.Parse(employeeNumberStr);
                int daysWorked = int.Parse(daysWorkedStr);
                decimal dailyWage = decimal.Parse(dailyWageStr);
                string result = $"Empleado: {employeeName}\n" +
                                $"Número de empleado: {employeeNumber}\n" +
                                $"Días trabajados: {daysWorked}\n" +
                                $"Sueldo diario: {dailyWage:C}\n";
                MessageBox.Show(result, "Información del Empleado", MessageBoxButtons.OK, MessageBoxIcon.Information);
                _currentEmployee = new EmployeeModel(employeeName, daysWorked, dailyWage, employeeNumber);
            }
            else
            {
                MessageBox.Show("Por favor, ingrese datos válidos en todos los campos.", "Error", MessageBoxButtons.OK, MessageBoxIcon.Error);
            }
        }

        private void btnExit_Click(object sender, EventArgs e)
        {
            this.Close();
        }

        private void btnCalculate_Click(object sender, EventArgs e)
        {
            if (_currentEmployee != null)
            {
                string salary = Convert.ToString(CalculateWage.CalculateTotalWage(_currentEmployee));
                txtSalary.Text = salary;
            }
            else
            {
                MessageBox.Show("Necesita capturar un empleado antes de calcular su sueldo.", "Error", MessageBoxButtons.OK, MessageBoxIcon.Warning);
            }
        }

        private void btnClear_Click(object sender, EventArgs e)
        {
            txtEmployeeNumber.Clear();
            txtName.Clear();
            txtDaysWorked.Clear();
            txtDailyWage.Clear();
            txtSalary.Clear();
            _currentEmployee = null;
        }
    }
}
