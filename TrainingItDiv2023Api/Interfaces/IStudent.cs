namespace TrainingItDiv2023Api.Interfaces
{
    public interface IStudent
    {
        public string Name { get; }

        public DateTime DateBirth { get; }

        public int IdGender { get; }

        public int IdReligion { get; }

        public string Email { get; }

        public string Address { get; }
    }
}