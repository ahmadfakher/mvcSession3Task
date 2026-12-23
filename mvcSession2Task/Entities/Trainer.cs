using mvcSession2Task.Entities.Enums;

namespace mvcSession2Task.Entities
{
    public class Trainer : GymUser
    {
        public DateTime HireDate { get; set; }
        public Specialities Specialities { get; set; }
        public ICollection<Session> Sessions { get; set; } = null!;
    }
}
