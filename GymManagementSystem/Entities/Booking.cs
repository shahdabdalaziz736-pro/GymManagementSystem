namespace GymManagementSystem.Entities
{
    public class Booking : BaseEntity
    {
        public int SessionId { get; set; }
        public Session Session { get; set; } = default!;

        public int MemberId { get; set; }
        public Member Member { get; set; } = default!;
    }
}
