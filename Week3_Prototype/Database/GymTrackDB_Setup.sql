IF DB_ID(N'GymTrackDB') IS NULL
BEGIN
    CREATE DATABASE GymTrackDB;
END
GO

USE GymTrackDB;
GO

IF OBJECT_ID(N'dbo.WorkoutPlans', N'U') IS NULL
BEGIN
    CREATE TABLE dbo.WorkoutPlans
    (
        PlanId INT IDENTITY(1,1) PRIMARY KEY,
        Goal NVARCHAR(100) NOT NULL,
        ExperienceLevel NVARCHAR(20) NOT NULL,
        WorkoutDays INT NOT NULL,

        CONSTRAINT CK_WorkoutPlans_Goal
            CHECK (LEN(LTRIM(RTRIM(Goal))) > 0),

        CONSTRAINT CK_WorkoutPlans_Experience
            CHECK (ExperienceLevel IN ('Beginner', 'Intermediate', 'Advanced')),

        CONSTRAINT CK_WorkoutPlans_Days
            CHECK (WorkoutDays BETWEEN 1 AND 7)
    );
END
GO
