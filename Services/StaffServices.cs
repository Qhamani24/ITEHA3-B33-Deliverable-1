using ITEHA3_B33_Deliverable_1.Models;
using System.Collections.Generic;
using System.ComponentModel.DataAnnotations;
using System.Linq;
using System.Security.Cryptography.X509Certificates;
using System.Threading.Tasks;

namespace ITEHA3_B33_Deliverable_1.Services
{
    // Simple Staff model for demonstration
    public class Staff
    {
        public int Id { get; set; }

        [Required (ErrorMessage = "Full Name is required.")]
        public required string FullName { get; set; }

        [Required(ErrorMessage = "Position is required.")]
        public required string Position { get; set; }

        [Required(ErrorMessage = "Unit is required.")]
        public required string Email { get; set; }
    }

    // StaffService class to manage staff members
    public class StaffServices
    {
        private readonly List<StaffMemeber> _staffMembers;
        private int _nextId = 1;

        // Constructor initializes the list
        public StaffServices()
        {
            _staffMembers = new List<StaffMemeber>();
        }

        // Create : Add a new staff member Constructor to initialize the staff members list
        public StaffMemeber AddStaffMember(StaffMemeber staffMember)
        {
            staffMember.Id = _nextId++;
            _staffMembers.Add(staffMember);
            return staffMember;
        }

        // Read: Get all staff members
        public List<StaffMemeber> GetAllStaffMembers()
        {
            return _staffMembers;
        }
        // Read: Get a staff member by ID
        public StaffMemeber? GetStaffMemberById(int id)
        {
            return _staffMembers.FirstOrDefault(s => s.Id == id);
        }

        // Update: Update a staff member's information
        public bool UpdateStaffMember(int id, StaffMemeber updatedStaffMember)
        {
            var existingStaffMember = GetStaffMemberById(id);
            if (existingStaffMember == null)
            {
                return false;
            }
            existingStaffMember.FullName = updatedStaffMember.FullName;
            existingStaffMember.Email = updatedStaffMember.Email;
            existingStaffMember.Position = updatedStaffMember.Position;
            existingStaffMember.Unit = updatedStaffMember.Unit;
            return true;
        }
        // Delete: Remove a staff member by ID
        public bool DeleteStaffMember(int id) {
            var staffMemberToDelete = GetStaffMemberById(id);
            if (staffMemberToDelete == null)
            {
                return false;
            }
            _staffMembers.Remove(staffMemberToDelete);
            return true;
        }
    }
}
