namespace mvcSession2Task.Entities
{
    public class Member: GymUser
    {
        public string? Photo { get; set; }
        public ICollection<Membership> MemberSubscriptions { get; set; } = null!;
    }
}
