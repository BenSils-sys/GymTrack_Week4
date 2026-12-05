
namespace Week3_Prototype
{
    public partial class Form1 : Form
    {
        public Form1()
        {
            InitializeComponent();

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

            lstPlans.Items.Add(plan);

            lblStatus.Text = "Status: Workout plan added successfully.";

            txtGoal.Clear();
            cmbExperience.SelectedIndex = -1;
            numDays.Value = 3;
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
                lstPlans.Items.Remove(lstPlans.SelectedItem);
                lblStatus.Text = "Status: Workout plan removed successfully.";
            }
        }

        private void Form1_Load(object sender, EventArgs e)
        {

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
    }
}
