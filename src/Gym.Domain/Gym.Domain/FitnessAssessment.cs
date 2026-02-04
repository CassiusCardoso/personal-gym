using System;
using System.Collections.Generic;
using System.Text;

namespace Gym.Domain
{
    public class FitnessAssessment
    {
        public Guid Id { get; private set; }
        public Guid ClientId { get; private set; }
        public Guid GymTeacherId { get; private set; }
        public DateTime AssessmentDate { get; private set; }
        public decimal Weight { get; private set; }
        public decimal Height { get; private set; }
        public decimal BodyFatPercentage { get; private set; }

        public string Observations { get; private set; }

        public WorkoutPlan WorkoutPlan { get; private set; }

        public FitnessAssessment(Guid id, Guid clientId, Guid gymTeacherId, DateTime assessmentDate, decimal weight, decimal height, decimal bodyFatPercentage, string observations, WorkoutPlan workoutPlan)
        {
            Id = id;
            ClientId = clientId;
            GymTeacherId = gymTeacherId;
            AssessmentDate = assessmentDate;
            Weight = weight;
            Height = height;
            BodyFatPercentage = bodyFatPercentage;
            Observations = observations;
            WorkoutPlan = workoutPlan;

            if(ClientId.Equals(Guid.Empty))
            {
                throw new ArgumentException("ClientId cannot be empty.");
            }
            if (GymTeacherId.Equals(Guid.Empty))
            {
                throw new ArgumentException("GymTeacherId cannot be empty.");
            }
        }
    }
}
