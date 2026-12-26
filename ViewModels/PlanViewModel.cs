namespace Gym_Management_System.ViewModels
{
    public class PlanViewModel
    {
        public int Id { get; set; }
        public string PlanName { get; set; } = null!;
        public string Description { get; set; } = default!;
        public int DurationDays { get; set; }
        public Decimal Price { get; set; }
        public bool IsActive { get; set; }
    }
}
