namespace Gym.Domain
{
    public class Client
    {
        public Guid Id { get; private set; }
        public string Name { get; private set; }
        public DateTime DateOfBirth { get; private set; }
        public string Email { get; private set; }

        public string RegistrationNumber { get; private set; }

        public Client(Guid id, string name, DateTime dateOfBirth, string email, string registrationNumber)
        {
            Id = id;
            Name = name;
            DateOfBirth = dateOfBirth;
            Email = email;
            RegistrationNumber = registrationNumber;
            
            if(DateOfBirth > DateTime.Now.AddYears(-12))
            {
                throw new ArgumentException("Client must be at least 12 years old.");
            }

        }

    }
}
