using System;
using System.Collections.Generic;
using System.Text;

namespace Gym.Domain
{
    public class GymTeacher
    {
        public Guid Id { get; private set; }
        public string Name { get; private set; }
        public string Specialty { get; private set; }
        public string PhoneNumber { get; private set; }
        public string RegistrationNumber { get; private set; }
        public DateTime DateOfBirth { get; private set; }
        public DateTime HireDate { get; private set; }

        public GymTeacher(Guid id, string name, string specialty, string phoneNumber, string registrationNumber, DateTime dateOfBirth, DateTime hireDate)
        {
            Id = id;
            Name = name;
            Specialty = specialty;
            PhoneNumber = phoneNumber;
            RegistrationNumber = registrationNumber;
            DateOfBirth = dateOfBirth;
            HireDate = hireDate;

            if(DateOfBirth > DateTime.Now.AddYears(-18))
            {
                throw new ArgumentException("Gym teacher must be at least 18 years old.");
            }

            if(string.IsNullOrWhiteSpace(Specialty))
            {
                throw new ArgumentException("Gym teach must have at least one specialty.");
            }
        }
    }
}
