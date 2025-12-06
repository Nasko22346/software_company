namespace software_company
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
            label1 = new Label();
            label2 = new Label();
            btnGenerateData = new Button();
            cmbClient = new ComboBox();
            txtClientRate = new TextBox();
            lblClient = new Label();
            cmbProjects = new ComboBox();
            cmbEmployee = new ComboBox();
            totalPayment = new TextBox();
            empSalary = new TextBox();
            label3 = new Label();
            label4 = new Label();
            label5 = new Label();
            SuspendLayout();
            // 
            // label1
            // 
            label1.AutoSize = true;
            label1.Location = new Point(55, 334);
            label1.Name = "label1";
            label1.Size = new Size(75, 20);
            label1.TabIndex = 0;
            label1.Text = "Employee";
            // 
            // label2
            // 
            label2.AutoSize = true;
            label2.Location = new Point(55, 217);
            label2.Name = "label2";
            label2.Size = new Size(55, 20);
            label2.TabIndex = 1;
            label2.Text = "Project";
            // 
            // btnGenerateData
            // 
            btnGenerateData.Location = new Point(201, 22);
            btnGenerateData.Name = "btnGenerateData";
            btnGenerateData.Size = new Size(135, 29);
            btnGenerateData.TabIndex = 8;
            btnGenerateData.Text = "Generate data";
            btnGenerateData.UseVisualStyleBackColor = true;
            btnGenerateData.Click += btnGenerateData_Click;
            // 
            // cmbClient
            // 
            cmbClient.FormattingEnabled = true;
            cmbClient.Location = new Point(201, 100);
            cmbClient.Name = "cmbClient";
            cmbClient.Size = new Size(216, 28);
            cmbClient.TabIndex = 9;
            cmbClient.SelectedValueChanged += cmbClient_SelectedValueChanged;
            // 
            // txtClientRate
            // 
            txtClientRate.Location = new Point(711, 102);
            txtClientRate.Name = "txtClientRate";
            txtClientRate.ReadOnly = true;
            txtClientRate.Size = new Size(125, 27);
            txtClientRate.TabIndex = 10;
            // 
            // lblClient
            // 
            lblClient.AutoSize = true;
            lblClient.Location = new Point(55, 103);
            lblClient.Name = "lblClient";
            lblClient.Size = new Size(47, 20);
            lblClient.TabIndex = 11;
            lblClient.Text = "Client";
            // 
            // cmbProjects
            // 
            cmbProjects.FormattingEnabled = true;
            cmbProjects.Location = new Point(201, 209);
            cmbProjects.Name = "cmbProjects";
            cmbProjects.Size = new Size(241, 28);
            cmbProjects.TabIndex = 12;
            cmbProjects.SelectedValueChanged += cmbProjects_SelectedValueChanged;
            // 
            // cmbEmployee
            // 
            cmbEmployee.FormattingEnabled = true;
            cmbEmployee.Location = new Point(201, 326);
            cmbEmployee.Name = "cmbEmployee";
            cmbEmployee.Size = new Size(241, 28);
            cmbEmployee.TabIndex = 13;
            cmbEmployee.SelectedValueChanged += cmbEmployee_SelectedValueChanged;
            // 
            // totalPayment
            // 
            totalPayment.Location = new Point(711, 210);
            totalPayment.Name = "totalPayment";
            totalPayment.ReadOnly = true;
            totalPayment.Size = new Size(125, 27);
            totalPayment.TabIndex = 14;
            // 
            // empSalary
            // 
            empSalary.Location = new Point(711, 328);
            empSalary.Name = "empSalary";
            empSalary.ReadOnly = true;
            empSalary.Size = new Size(125, 27);
            empSalary.TabIndex = 15;
            // 
            // label3
            // 
            label3.AutoSize = true;
            label3.Location = new Point(517, 109);
            label3.Name = "label3";
            label3.Size = new Size(125, 20);
            label3.TabIndex = 16;
            label3.Text = "Paymern per hour";
            // 
            // label4
            // 
            label4.AutoSize = true;
            label4.Location = new Point(517, 217);
            label4.Name = "label4";
            label4.Size = new Size(178, 20);
            label4.TabIndex = 17;
            label4.Text = "Total payment for project";
            // 
            // label5
            // 
            label5.AutoSize = true;
            label5.Location = new Point(517, 335);
            label5.Name = "label5";
            label5.Size = new Size(117, 20);
            label5.TabIndex = 18;
            label5.Text = "Employee salary";
            // 
            // Form1
            // 
            AutoScaleDimensions = new SizeF(8F, 20F);
            AutoScaleMode = AutoScaleMode.Font;
            ClientSize = new Size(953, 450);
            Controls.Add(label5);
            Controls.Add(label4);
            Controls.Add(label3);
            Controls.Add(empSalary);
            Controls.Add(totalPayment);
            Controls.Add(cmbEmployee);
            Controls.Add(cmbProjects);
            Controls.Add(lblClient);
            Controls.Add(txtClientRate);
            Controls.Add(cmbClient);
            Controls.Add(btnGenerateData);
            Controls.Add(label2);
            Controls.Add(label1);
            FormBorderStyle = FormBorderStyle.FixedSingle;
            MaximizeBox = false;
            Name = "Form1";
            StartPosition = FormStartPosition.CenterScreen;
            Text = "Form1";
            Load += Form1_Load;
            ResumeLayout(false);
            PerformLayout();
        }

        #endregion

        private Label label1;
        private Label label2;
        private Button btnGenerateData;
        private ComboBox cmbClient;
        private TextBox txtClientRate;
        private Label lblClient;
        private ComboBox cmbProjects;
        private ComboBox cmbEmployee;
        private TextBox totalPayment;
        private TextBox empSalary;
        private Label label3;
        private Label label4;
        private Label label5;
    }
}
