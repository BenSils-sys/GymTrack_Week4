
using System;

namespace Week3_Prototype
{
    public class WorkoutPlan
    {
        public string Goal { get; }
        public string ExperienceLevel { get; }
        public int WorkoutDays { get; private set; }

        public WorkoutPlan(string goal,string experienceLevel, int workoutDays)
        {
            if (workoutDays < 1 || workoutDays > 7)
            {
                throw new ArgumentOutOfRangeException(
                    nameof (workoutDays),
                    "The workout days must be between 1 and 7");
            }

            Goal = goal;
            ExperienceLevel = experienceLevel;
            WorkoutDays = workoutDays;
        }

        public void DisplayPlan()
        {
            Console.WriteLine("Workout Goal: " + Goal);
            Console.WriteLine("Experience Level: " + ExperienceLevel);
            Console.WriteLine("Workout Days: " + WorkoutDays);
        }

        public bool UpdateWorkoutDays(int newDays)
        {
            if (newDays < 1 || newDays >7)
            {
                return false;
            }

            WorkoutDays = newDays;
            return true;
        }

        public override string ToString()
        {
            return Goal + " | " + ExperienceLevel + " | "
                + WorkoutDays +" days/week";
        }
    }
}
