namespace Gym_Management_System.Entities
{
    public class Plan:BaseEntity
    {
        public string Name { get; set; } = null!;
        public string Description { get; set; } = default!;
        public int DurationDays { get; set; }
        public Decimal Price { get; set; }
        public bool IsActive { get; set; }
        public ICollection<MemberShip> PlanSubscriptions { get; set; } = null!;
    }
}
