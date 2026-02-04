using System;
using System.Collections.Generic;
using System.Text;

namespace Gym.Domain
{
    public class WorkoutPlan
    {
        public Guid Id { get; private set; }
        public Guid ClientId { get; private set; }
        public Guid GymTeacherId { get; private set; }
        public DateTime StartDate { get; private set; }
        public DateTime EndDate { get; private set; }
        public string Description { get; private set; }
        public string WorkoutStatus { get; private set; }
        public WorkoutPlan(Guid id, Guid clientId, Guid gymTeacherId, DateTime startDate, DateTime endDate, string description, string workoutStatus)
        {
            Id = id;
            ClientId = clientId;
            GymTeacherId = gymTeacherId;
            StartDate = startDate;
            EndDate = endDate;
            Description = description;
            WorkoutStatus = workoutStatus;

            if (ClientId.Equals(Guid.Empty))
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
