namespace ITEHA3_B33_Deliverable_1.Models
{
    public class StaffMemeber
    {
        // StaffMembers.cs Model with properties for Id, FullName, Email, Position, and Unit
        public int Id { get; set; }
        public required string FullName { get; set; }
        public required string Email { get; set; }
        public required string Position { get; set; }
        public required string Unit { get; set; }


    }
}
