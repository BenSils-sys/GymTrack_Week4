
using Microsoft.Data.SqlClient;
using System.Data;

namespace Week3_Prototype
{
    public class DatabaseHelper
    {
        private readonly string connectionString =
            @"Data Source=(localdb)\MSSQLLocalDB;Initial Catalog=GymTrackDB;Integrated Security=True;Connect Timeout=30;TrustServerCertificate=True";

        public SqlConnection GetConnection()
        {
            return new SqlConnection(connectionString);
        }

        public bool AddWorkoutPlan(WorkoutPlan plan)
        {
            using (SqlConnection connection = GetConnection())
            {
                string query = @"INSERT INTO WorkoutPlans
                         (Goal, ExperienceLevel, WorkoutDays)
                         VALUES
                         (@Goal,@ExperienceLevel, @WorkoutDays)";

                using (SqlCommand command = new SqlCommand(query, connection))
                {
                    command.Parameters.Add("@Goal", SqlDbType.NVarChar, 100).Value = plan.Goal;
                    command.Parameters.Add("@ExperienceLevel", SqlDbType.NVarChar, 20).Value = plan.ExperienceLevel;
                    command.Parameters.Add("@WorkoutDays", SqlDbType.Int).Value = plan.WorkoutDays;

                    connection.Open();

                    return command.ExecuteNonQuery() >0;
                }
            }
        }
        public DataTable GetAllWorkoutPlans()
        {
            using (SqlConnection connection = GetConnection())
            {
                string query ="SELECT * FROM WorkoutPlans";

                using (SqlCommand command=new SqlCommand(query, connection))
                {
                    using (SqlDataAdapter adapter = new SqlDataAdapter(command))
                    {
                        DataTable table = new DataTable();
                        adapter.Fill(table);
                        return table;
                    }
                }
            }
        }


        public bool UpdateWorkoutPlan(int planId, WorkoutPlan plan)
        {
            using (SqlConnection connection = GetConnection())
            {
                string query = @"UPDATE WorkoutPlans
                         SET Goal = @Goal,
                             ExperienceLevel = @ExperienceLevel,
                             WorkoutDays = @WorkoutDays
                         WHERE PlanId = @PlanId";

                using (SqlCommand command = new SqlCommand(query, connection))
                {
                    command.Parameters.Add("@PlanId", SqlDbType.Int).Value = planId;
                    command.Parameters.Add("@Goal", SqlDbType.NVarChar, 100).Value = plan.Goal;
                    command.Parameters.Add("@ExperienceLevel", SqlDbType.NVarChar, 20).Value = plan.ExperienceLevel;
                    command.Parameters.Add("@WorkoutDays", SqlDbType.Int).Value = plan.WorkoutDays;
                    connection.Open();
                    return command.ExecuteNonQuery() > 0;
                }
            }
        }



        public bool DeleteWorkoutPlan(int planId)
        {
            using (SqlConnection connection = GetConnection())
            {
                string query = "DELETE FROM WorkoutPlans WHERE PlanId = @PlanId";

                using (SqlCommand command = new SqlCommand(query, connection))
                {
                    command.Parameters.Add("@PlanId", SqlDbType.Int).Value =planId;
                    connection.Open();
                    return command.ExecuteNonQuery()>0;
                }
            }
        }



    }
}

