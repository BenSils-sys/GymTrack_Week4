namespace Week3_Prototype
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
            lblTitle = new Label();
            lblGoal = new Label();
            txtGoal = new TextBox();
            lblExperience = new Label();
            cmbExperience = new ComboBox();
            lblDays = new Label();
            numDays = new NumericUpDown();
            btnAdd = new Button();
            lblPlans = new Label();
            lstPlans = new ListBox();
            lblStatus = new Label();
            btnRemove = new Button();
            btnUpdate = new Button();
            ((System.ComponentModel.ISupportInitialize)numDays).BeginInit();
            SuspendLayout();
            // 
            // lblTitle
            // 
            lblTitle.AutoSize = true;
            lblTitle.Location = new Point(19, 18);
            lblTitle.Name = "lblTitle";
            lblTitle.Size = new Size(241, 20);
            lblTitle.TabIndex = 0;
            lblTitle.Text = "GymTrack - Workout PLan Manager";
            lblTitle.Click += label1_Click;
            // 
            // lblGoal
            // 
            lblGoal.AutoSize = true;
            lblGoal.Location = new Point(19, 53);
            lblGoal.Name = "lblGoal";
            lblGoal.Size = new Size(100, 20);
            lblGoal.TabIndex = 1;
            lblGoal.Text = "Workout Goal";
            // 
            // txtGoal
            // 
            txtGoal.Location = new Point(19, 76);
            txtGoal.Name = "txtGoal";
            txtGoal.Size = new Size(575, 27);
            txtGoal.TabIndex = 0;
            // 
            // lblExperience
            // 
            lblExperience.AutoSize = true;
            lblExperience.Location = new Point(19, 122);
            lblExperience.Name = "lblExperience";
            lblExperience.Size = new Size(119, 20);
            lblExperience.TabIndex = 3;
            lblExperience.Text = "Experience Level";
            lblExperience.Click += lblExperience_Click;
            // 
            // cmbExperience
            // 
            cmbExperience.DropDownStyle = ComboBoxStyle.DropDownList;
            cmbExperience.FormattingEnabled = true;
            cmbExperience.Location = new Point(19, 145);
            cmbExperience.Name = "cmbExperience";
            cmbExperience.Size = new Size(575, 28);
            cmbExperience.TabIndex = 1;
            cmbExperience.SelectedIndexChanged += cmbExperience_SelectedIndexChanged;
            // 
            // lblDays
            // 
            lblDays.AutoSize = true;
            lblDays.Location = new Point(19, 186);
            lblDays.Name = "lblDays";
            lblDays.Size = new Size(167, 20);
            lblDays.TabIndex = 5;
            lblDays.Text = "Workout Days per Week";
            lblDays.Click += lblDays_Click;
            // 
            // numDays
            // 
            numDays.Location = new Point(19, 209);
            numDays.Maximum = new decimal(new int[] { 7, 0, 0, 0 });
            numDays.Minimum = new decimal(new int[] { 1, 0, 0, 0 });
            numDays.Name = "numDays";
            numDays.Size = new Size(575, 27);
            numDays.TabIndex = 2;
            numDays.Value = new decimal(new int[] { 3, 0, 0, 0 });
            numDays.ValueChanged += numDays_ValueChanged;
            // 
            // btnAdd
            // 
            btnAdd.Location = new Point(19, 255);
            btnAdd.Name = "btnAdd";
            btnAdd.Size = new Size(201, 29);
            btnAdd.TabIndex = 3;
            btnAdd.Text = "Add Plan";
            btnAdd.UseVisualStyleBackColor = true;
            btnAdd.Click += button1_Click;
            // 
            // lblPlans
            // 
            lblPlans.AutoSize = true;
            lblPlans.Location = new Point(19, 318);
            lblPlans.Name = "lblPlans";
            lblPlans.Size = new Size(103, 20);
            lblPlans.TabIndex = 9;
            lblPlans.Text = "Workout Plans";
            // 
            // lstPlans
            // 
            lstPlans.FormattingEnabled = true;
            lstPlans.Location = new Point(19, 342);
            lstPlans.Name = "lstPlans";
            lstPlans.Size = new Size(575, 124);
            lstPlans.TabIndex = 5;
            // 
            // lblStatus
            // 
            lblStatus.AutoSize = true;
            lblStatus.ForeColor = Color.FromArgb(0, 192, 0);
            lblStatus.Location = new Point(19, 468);
            lblStatus.Name = "lblStatus";
            lblStatus.Size = new Size(97, 20);
            lblStatus.TabIndex = 11;
            lblStatus.Text = "Status: Ready";
            lblStatus.Click += label2_Click;
            // 
            // btnRemove
            // 
            btnRemove.Location = new Point(393, 255);
            btnRemove.Name = "btnRemove";
            btnRemove.Size = new Size(201, 29);
            btnRemove.TabIndex = 4;
            btnRemove.Text = "Remove Plan";
            btnRemove.UseVisualStyleBackColor = true;
            btnRemove.Click += btnRemove_Click;
            // 
            // btnUpdate
            // 
            btnUpdate.Location = new Point(210, 294);
            btnUpdate.Name = "btnUpdate";
            btnUpdate.Size = new Size(201, 29);
            btnUpdate.TabIndex = 12;
            btnUpdate.Text = "Update";
            btnUpdate.UseVisualStyleBackColor = true;
            btnUpdate.Click += btnUpdate_Click;
            // 
            // Form1
            // 
            AutoScaleDimensions = new SizeF(8F, 20F);
            AutoScaleMode = AutoScaleMode.Font;
            ClientSize = new Size(632, 503);
            Controls.Add(btnUpdate);
            Controls.Add(btnRemove);
            Controls.Add(lblStatus);
            Controls.Add(lstPlans);
            Controls.Add(lblPlans);
            Controls.Add(btnAdd);
            Controls.Add(numDays);
            Controls.Add(lblDays);
            Controls.Add(cmbExperience);
            Controls.Add(lblExperience);
            Controls.Add(txtGoal);
            Controls.Add(lblGoal);
            Controls.Add(lblTitle);
            Name = "Form1";
            StartPosition = FormStartPosition.CenterScreen;
            Text = "GymTrack - Workout Plan Manager";
            Load += Form1_Load;
            ((System.ComponentModel.ISupportInitialize)numDays).EndInit();
            ResumeLayout(false);
            PerformLayout();
        }

        #endregion
        private Label lblTitle;
        private Label lblGoal;
        private TextBox txtGoal;
        private Label lblExperience;
        private ComboBox cmbExperience;
        private Label lblDays;
        private NumericUpDown numDays;
        private Button btnAdd;
        private Button btnRemove;
        private Label lblPlans;
        private ListBox lstPlans;
        private Label lblStatus;
        private Button btnUpdate;
    }
}
