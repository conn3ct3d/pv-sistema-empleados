namespace SueldoEmpleado
{
    partial class Form1
    {
        /// <summary>
        ///  Required designer variable.
        /// </summary>
        private System.ComponentModel.IContainer components = null;

        /// <summary>
        ///  Clean up any resources being used.
        /// </summary>
        /// <param name="disposing">true if managed resources should be disposed; otherwise, false.</param>
        protected override void Dispose(bool disposing)
        {
            if (disposing && (components != null))
            {
                components.Dispose();
            }
            base.Dispose(disposing);
        }

        #region Windows Form Designer generated code

        /// <summary>
        ///  Required method for Designer support - do not modify
        ///  the contents of this method with the code editor.
        /// </summary>
        private void InitializeComponent()
        {
            txtName = new TextBox();
            txtEmployeeNumber = new TextBox();
            txtDaysWorked = new TextBox();
            txtDailyWage = new TextBox();
            txtSalary = new TextBox();
            btnSave = new Button();
            btnCalculate = new Button();
            btnClear = new Button();
            btnExit = new Button();
            lblName = new Label();
            lblEmployeeNumber = new Label();
            lblDaysWorked = new Label();
            lblDailyWage = new Label();
            lblSalary = new Label();
            grpEmployeeInfo = new GroupBox();
            grpSalaryInfo = new GroupBox();
            grpEmployeeInfo.SuspendLayout();
            grpSalaryInfo.SuspendLayout();
            SuspendLayout();
            // 
            // txtName
            // 
            txtName.Location = new Point(160, 35);
            txtName.Name = "txtName";
            txtName.Size = new Size(250, 27);
            txtName.TabIndex = 0;
            // 
            // txtEmployeeNumber
            // 
            txtEmployeeNumber.Location = new Point(160, 75);
            txtEmployeeNumber.Name = "txtEmployeeNumber";
            txtEmployeeNumber.Size = new Size(250, 27);
            txtEmployeeNumber.TabIndex = 1;
            // 
            // txtDaysWorked
            // 
            txtDaysWorked.Location = new Point(160, 115);
            txtDaysWorked.Name = "txtDaysWorked";
            txtDaysWorked.Size = new Size(250, 27);
            txtDaysWorked.TabIndex = 2;
            // 
            // txtDailyWage
            // 
            txtDailyWage.Location = new Point(160, 155);
            txtDailyWage.Name = "txtDailyWage";
            txtDailyWage.Size = new Size(250, 27);
            txtDailyWage.TabIndex = 3;
            // 
            // txtSalary
            // 
            txtSalary.Font = new Font("Segoe UI", 12F, FontStyle.Bold);
            txtSalary.Location = new Point(160, 38);
            txtSalary.Name = "txtSalary";
            txtSalary.ReadOnly = true;
            txtSalary.Size = new Size(250, 34);
            txtSalary.TabIndex = 4;
            txtSalary.TextAlign = HorizontalAlignment.Center;
            // 
            // btnSave
            // 
            btnSave.BackColor = Color.FromArgb(225, 245, 254);
            btnSave.FlatStyle = FlatStyle.Flat;
            btnSave.Location = new Point(22, 381);
            btnSave.Name = "btnSave";
            btnSave.Size = new Size(120, 40);
            btnSave.TabIndex = 5;
            btnSave.Text = "Guardar";
            btnSave.UseVisualStyleBackColor = false;
            btnSave.Click += btnSave_Click;
            // 
            // btnCalculate
            // 
            btnCalculate.BackColor = Color.FromArgb(200, 230, 201);
            btnCalculate.FlatStyle = FlatStyle.Flat;
            btnCalculate.Font = new Font("Segoe UI", 9F, FontStyle.Bold);
            btnCalculate.Location = new Point(159, 381);
            btnCalculate.Name = "btnCalculate";
            btnCalculate.Size = new Size(120, 40);
            btnCalculate.TabIndex = 6;
            btnCalculate.Text = "Calcular";
            btnCalculate.UseVisualStyleBackColor = false;
            btnCalculate.Click += btnCalculate_Click;
            // 
            // btnClear
            // 
            btnClear.BackColor = Color.FromArgb(255, 224, 192);
            btnClear.FlatStyle = FlatStyle.Flat;
            btnClear.Location = new Point(296, 381);
            btnClear.Name = "btnClear";
            btnClear.Size = new Size(120, 40);
            btnClear.TabIndex = 7;
            btnClear.Text = "Nuevo";
            btnClear.UseVisualStyleBackColor = false;
            btnClear.Click += btnClear_Click;
            // 
            // btnExit
            // 
            btnExit.BackColor = Color.FromArgb(255, 205, 210);
            btnExit.FlatStyle = FlatStyle.Flat;
            btnExit.Location = new Point(433, 381);
            btnExit.Name = "btnExit";
            btnExit.Size = new Size(120, 40);
            btnExit.TabIndex = 8;
            btnExit.Text = "Salir";
            btnExit.UseVisualStyleBackColor = false;
            btnExit.Click += btnExit_Click;
            // 
            // lblName
            // 
            lblName.AutoSize = true;
            lblName.Location = new Point(20, 38);
            lblName.Name = "lblName";
            lblName.Size = new Size(136, 20);
            lblName.TabIndex = 9;
            lblName.Text = "Nombre Empleado";
            // 
            // lblEmployeeNumber
            // 
            lblEmployeeNumber.AutoSize = true;
            lblEmployeeNumber.Location = new Point(20, 78);
            lblEmployeeNumber.Name = "lblEmployeeNumber";
            lblEmployeeNumber.Size = new Size(104, 20);
            lblEmployeeNumber.TabIndex = 10;
            lblEmployeeNumber.Text = "No. Empleado";
            // 
            // lblDaysWorked
            // 
            lblDaysWorked.AutoSize = true;
            lblDaysWorked.Location = new Point(20, 118);
            lblDaysWorked.Name = "lblDaysWorked";
            lblDaysWorked.Size = new Size(115, 20);
            lblDaysWorked.TabIndex = 11;
            lblDaysWorked.Text = "Dias Trabajados";
            // 
            // lblDailyWage
            // 
            lblDailyWage.AutoSize = true;
            lblDailyWage.Location = new Point(20, 158);
            lblDailyWage.Name = "lblDailyWage";
            lblDailyWage.Size = new Size(100, 20);
            lblDailyWage.TabIndex = 12;
            lblDailyWage.Text = "Salario Diario";
            // 
            // lblSalary
            // 
            lblSalary.AutoSize = true;
            lblSalary.Font = new Font("Segoe UI", 10F, FontStyle.Bold);
            lblSalary.Location = new Point(20, 44);
            lblSalary.Name = "lblSalary";
            lblSalary.Size = new Size(109, 23);
            lblSalary.TabIndex = 13;
            lblSalary.Text = "Salario Total";
            // 
            // grpEmployeeInfo
            // 
            grpEmployeeInfo.Controls.Add(lblName);
            grpEmployeeInfo.Controls.Add(txtName);
            grpEmployeeInfo.Controls.Add(lblDailyWage);
            grpEmployeeInfo.Controls.Add(txtEmployeeNumber);
            grpEmployeeInfo.Controls.Add(lblDaysWorked);
            grpEmployeeInfo.Controls.Add(txtDaysWorked);
            grpEmployeeInfo.Controls.Add(lblEmployeeNumber);
            grpEmployeeInfo.Controls.Add(txtDailyWage);
            grpEmployeeInfo.Location = new Point(22, 22);
            grpEmployeeInfo.Name = "grpEmployeeInfo";
            grpEmployeeInfo.Size = new Size(531, 206);
            grpEmployeeInfo.TabIndex = 14;
            grpEmployeeInfo.TabStop = false;
            grpEmployeeInfo.Text = "Informacion del Empleado";
            // 
            // grpSalaryInfo
            // 
            grpSalaryInfo.Controls.Add(lblSalary);
            grpSalaryInfo.Controls.Add(txtSalary);
            grpSalaryInfo.Location = new Point(22, 245);
            grpSalaryInfo.Name = "grpSalaryInfo";
            grpSalaryInfo.Size = new Size(531, 106);
            grpSalaryInfo.TabIndex = 15;
            grpSalaryInfo.TabStop = false;
            grpSalaryInfo.Text = "Detalles del Salario";
            // 
            // Form1
            // 
            AutoScaleDimensions = new SizeF(8F, 20F);
            AutoScaleMode = AutoScaleMode.Font;
            BackColor = Color.WhiteSmoke;
            ClientSize = new Size(579, 451);
            Controls.Add(grpSalaryInfo);
            Controls.Add(grpEmployeeInfo);
            Controls.Add(btnExit);
            Controls.Add(btnClear);
            Controls.Add(btnCalculate);
            Controls.Add(btnSave);
            Font = new Font("Segoe UI", 9F);
            FormBorderStyle = FormBorderStyle.FixedSingle;
            MaximizeBox = false;
            Name = "Form1";
            StartPosition = FormStartPosition.CenterScreen;
            Text = "Calcular Salario del Empleado";
            grpEmployeeInfo.ResumeLayout(false);
            grpEmployeeInfo.PerformLayout();
            grpSalaryInfo.ResumeLayout(false);
            grpSalaryInfo.PerformLayout();
            ResumeLayout(false);

        }

        #endregion

        private System.Windows.Forms.TextBox txtName;
        private System.Windows.Forms.TextBox txtEmployeeNumber;
        private System.Windows.Forms.TextBox txtDaysWorked;
        private System.Windows.Forms.TextBox txtDailyWage;
        private System.Windows.Forms.TextBox txtSalary;
        private System.Windows.Forms.Button btnSave;
        private System.Windows.Forms.Button btnCalculate;
        private System.Windows.Forms.Button btnClear;
        private System.Windows.Forms.Button btnExit;
        private System.Windows.Forms.Label lblName;
        private System.Windows.Forms.Label lblEmployeeNumber;
        private System.Windows.Forms.Label lblDaysWorked;
        private System.Windows.Forms.Label lblDailyWage;
        private System.Windows.Forms.Label lblSalary;
        private System.Windows.Forms.GroupBox grpEmployeeInfo;
        private System.Windows.Forms.GroupBox grpSalaryInfo;
    }
}
