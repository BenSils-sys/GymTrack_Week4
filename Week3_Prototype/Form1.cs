
using System;
using System.Data;
using System.Windows.Forms;
using System.Collections.Generic;

namespace Week3_Prototype
{
    public partial class Form1 : Form
    {
        private DatabaseHelper db = new DatabaseHelper();
        public Form1()
        {
            InitializeComponent();
            lstPlans.DisplayMember = "Value";
            cmbExperience.Items.Add("Beginner");
            cmbExperience.Items.Add("Intermediate");
            cmbExperience.Items.Add("Advanced");
        }

        private void button1_Click(object sender, EventArgs e)
        {
            string goal = txtGoal.Text.Trim();

            if (goal == "")
            {
                MessageBox.Show("Please enter a workout goal.");
                return;
            }
            if (goal.Length > 100)
            {
                MessageBox.Show("Workout goal must not exceed 100 characters.");
                return;
            }

            if (cmbExperience.SelectedIndex == -1)
            {
                MessageBox.Show("Please select an experience level.");
                return;
            }

            WorkoutPlan plan = new WorkoutPlan(
                goal,
                cmbExperience.Text,
                (int)numDays.Value
            );

            try
            {
                bool success = db.AddWorkoutPlan(plan);

                if (success)
                {
                    LoadWorkoutPlans();

                    lblStatus.Text = "Status: Workout plan added successfully.";

                    txtGoal.Clear();
                    cmbExperience.SelectedIndex = -1;
                    numDays.Value = 3;
                }
            }
            catch (Exception ex)
            {
                MessageBox.Show(
                    "Unable to save workout plan. Please try again.\n\n" + ex.Message
                );
            }
        }

        private void btnRemove_Click(object sender, EventArgs e)
        {
            if (lstPlans.SelectedItem == null)
            {
                MessageBox.Show("Please select a workout plan to remove.");
                return;
            }

            DialogResult result = MessageBox.Show(
                "Are you sure you want to remove this workout plan?",
                "Confirm Removal",
                MessageBoxButtons.YesNo,
                MessageBoxIcon.Question
            );

            if (result == DialogResult.Yes)
            {
                try
                {
                    KeyValuePair<int, WorkoutPlan> selectedPlan =
                        (KeyValuePair<int, WorkoutPlan>)lstPlans.SelectedItem;

                    bool success = db.DeleteWorkoutPlan(selectedPlan.Key);

                    if (success)
                    {
                        LoadWorkoutPlans();
                        lblStatus.Text = "Status: Workout plan removed successfully";
                    }
                    else
                    {
                        MessageBox.Show("The selected workout plan was not found");
                    }
                }
                catch (Exception ex)
                {
                    MessageBox.Show(
                        "Unable to remove workout plan. Please try again.\n" + ex.Message
                    );
                }
            }
        }

        private void Form1_Load(object sender, EventArgs e)
        {
            LoadWorkoutPlans();
        }

        private void LoadWorkoutPlans()
        {
            try
            {
                lstPlans.Items.Clear();

                DataTable table = db.GetAllWorkoutPlans();

                foreach (DataRow row in table.Rows)
                {
                    WorkoutPlan plan = new WorkoutPlan(
                        row["Goal"].ToString(),
                        row["ExperienceLevel"].ToString(),
                        Convert.ToInt32(row["WorkoutDays"])
                    );

                    lstPlans.Items.Add(new KeyValuePair<int, WorkoutPlan>(
                        Convert.ToInt32(row["PlanId"]),
                        plan
                    ));
                }
            }
            catch (Exception ex)
            {
                MessageBox.Show(
                    "Unable to load workout plans. Please check the database connection.\n\n" + ex.Message
                );
            }
        }

        private void label1_Click(object sender, EventArgs e)
        {

        }

        private void lblExperience_Click(object sender, EventArgs e)
        {

        }

        private void numDays_ValueChanged(object sender, EventArgs e)
        {

        }

        private void lblDays_Click(object sender, EventArgs e)
        {

        }

        private void cmbExperience_SelectedIndexChanged(object sender, EventArgs e)
        {

        }

        private void label2_Click(object sender, EventArgs e)
        {

        }

        private void btnUpdate_Click(object sender, EventArgs e)
        {
            if (lstPlans.SelectedItem == null)
            {
                MessageBox.Show("Please select a workout plan to update.");
                return;
            }

            string goal = txtGoal.Text.Trim();

            if (goal == "")
            {
                MessageBox.Show("Please enter a workout goal.");
                return;
            }
            if (goal.Length > 100)
            {
                MessageBox.Show("Workout goal must not exceed 100 characters.");
                return;
            }

            if (cmbExperience.SelectedIndex == -1)
            {
                MessageBox.Show("Please select an experience level.");
                return;
            }

            try
            {
                KeyValuePair<int, WorkoutPlan> selectedPlan =
                    (KeyValuePair<int, WorkoutPlan>)lstPlans.SelectedItem;

                WorkoutPlan updatedPlan = new WorkoutPlan(
                    goal,
                    cmbExperience.Text,
                    (int)numDays.Value
                );

                bool success = db.UpdateWorkoutPlan(selectedPlan.Key, updatedPlan);

                if (success)
                {
                    LoadWorkoutPlans();
                    lblStatus.Text = "Status: Workout plan updated successfully.";
                }
                else
                {
                    MessageBox.Show("The selected workout plan was not found.");
                }
            }
            catch (Exception ex)
            {
                MessageBox.Show(
                    "Unable to update workout plan. Please try again.\n\n" + ex.Message
                );
            }
        }
    }
}
