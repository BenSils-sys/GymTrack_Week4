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
            this.lblTitle = new Label();
            this.lblGoal = new Label();
            this.txtGoal = new TextBox();
            this.lblExperience = new Label();
            this.cmbExperience = new ComboBox();
            this.lblDays = new Label();
            numDays = new NumericUpDown();
            this.btnAdd = new Button();
            lblPlans = new Label();
            lstPlans = new ListBox();
            lblStatus = new Label();
            btnRemove = new Button();
            ((System.ComponentModel.ISupportInitialize)numDays).BeginInit();
            SuspendLayout();
            // 
            // lblTitle
            // 
            this.lblTitle.AutoSize = true;
            this.lblTitle.Location = new Point(19, 18);
            this.lblTitle.Name = "lblTitle";
            this.lblTitle.Size = new Size(241, 20);
            this.lblTitle.TabIndex = 0;
            this.lblTitle.Text = "GymTrack - Workout PLan Manager";
            this.lblTitle.Click += this.label1_Click;
            // 
            // lblGoal
            // 
            this.lblGoal.AutoSize = true;
            this.lblGoal.Location = new Point(19, 53);
            this.lblGoal.Name = "lblGoal";
            this.lblGoal.Size = new Size(100, 20);
            this.lblGoal.TabIndex = 1;
            this.lblGoal.Text = "Workout Goal";
            // 
            // txtGoal
            // 
            this.txtGoal.Location = new Point(19, 76);
            this.txtGoal.Name = "txtGoal";
            this.txtGoal.Size = new Size(575, 27);
            this.txtGoal.TabIndex = 0;
            // 
            // lblExperience
            // 
            this.lblExperience.AutoSize = true;
            this.lblExperience.Location = new Point(19, 122);
            this.lblExperience.Name = "lblExperience";
            this.lblExperience.Size = new Size(119, 20);
            this.lblExperience.TabIndex = 3;
            this.lblExperience.Text = "Experience Level";
            this.lblExperience.Click += this.lblExperience_Click;
            // 
            // cmbExperience
            // 
            this.cmbExperience.FormattingEnabled = true;
            this.cmbExperience.DropDownStyle = ComboBoxStyle.DropDownList;
            this.cmbExperience.Location = new Point(19, 145);
            this.cmbExperience.Name = "cmbExperience";
            this.cmbExperience.Size = new Size(575, 28);
            this.cmbExperience.TabIndex = 1;
            this.cmbExperience.SelectedIndexChanged += this.cmbExperience_SelectedIndexChanged;
            // 
            // lblDays
            // 
            this.lblDays.AutoSize = true;
            this.lblDays.Location = new Point(19, 186);
            this.lblDays.Name = "lblDays";
            this.lblDays.Size = new Size(167, 20);
            this.lblDays.TabIndex = 5;
            this.lblDays.Text = "Workout Days per Week";
            this.lblDays.Click += this.lblDays_Click;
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
            this.btnAdd.Location = new Point(59, 255);
            this.btnAdd.Name = "btnAdd";
            this.btnAdd.Size = new Size(201, 29);
            this.btnAdd.TabIndex = 3;
            this.btnAdd.Text = "Add Plan";
            this.btnAdd.UseVisualStyleBackColor = true;
            this.btnAdd.Click += this.button1_Click;
            // 
            // lblPlans
            // 
            lblPlans.AutoSize = true;
            lblPlans.Location = new Point(19, 297);
            lblPlans.Name = "lblPlans";
            lblPlans.Size = new Size(103, 20);
            lblPlans.TabIndex = 9;
            lblPlans.Text = "Workout Plans";
            // 
            // lstPlans
            // 
            lstPlans.FormattingEnabled = true;
            lstPlans.Location = new Point(19, 321);
            lstPlans.Name = "lstPlans";
            lstPlans.Size = new Size(575, 124);
            lstPlans.TabIndex = 5;
            // 
            // lblStatus
            // 
            lblStatus.AutoSize = true;
            lblStatus.ForeColor = Color.FromArgb(0, 192, 0);
            lblStatus.Location = new Point(19, 450);
            lblStatus.Name = "lblStatus";
            lblStatus.Size = new Size(97, 20);
            lblStatus.TabIndex = 11;
            lblStatus.Text = "Status: Ready";
            lblStatus.Click += label2_Click;
            // 
            // btnRemove
            // 
            btnRemove.Location = new Point(347, 255);
            btnRemove.Name = "btnRemove";
            btnRemove.Size = new Size(201, 29);
            btnRemove.TabIndex = 4;
            btnRemove.Text = "Remove Plan";
            btnRemove.UseVisualStyleBackColor = true;
            this.btnRemove.Click += this.btnRemove_Click;
            // 
            // Form1
            // 
            AutoScaleDimensions = new SizeF(8F, 20F);
            AutoScaleMode = AutoScaleMode.Font;
            ClientSize = new Size(632, 503);
            Controls.Add(btnRemove);
            Controls.Add(lblStatus);
            Controls.Add(lstPlans);
            Controls.Add(lblPlans);
            Controls.Add(this.btnAdd);
            Controls.Add(numDays);
            Controls.Add(this.lblDays);
            Controls.Add(this.cmbExperience);
            Controls.Add(this.lblExperience);
            Controls.Add(this.txtGoal);
            Controls.Add(this.lblGoal);
            Controls.Add(this.lblTitle);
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
    }
}
