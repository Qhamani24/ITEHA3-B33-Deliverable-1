namespace ITEHA3_B33_Deliverable_1.Controllers;
using Microsoft.AspNetCore.Http;
using ITEHA3_B33_Deliverable_1.Services;
using ITEHA3_B33_Deliverable_1.Models;
using System.Collections.Generic;
using Microsoft.AspNetCore.Mvc;

public class StaffController : Controller
{
    private static List<StaffMemeber> staffMembers = new List<StaffMemeber>();

    // Helper: Check if the user is authenticated as an admin
    private bool IsAuthenticated()
    {
        return HttpContext.Session.GetString("AdminSession") == "true";
    }

    // Read: Display the list of staff members
    public IActionResult Index()
    {
        if (!IsAuthenticated())
        {
            return RedirectToAction("Login", "Access");
        }
        return View(staffMembers);
    }

    // Create: Show the form to add a new staff member
    public IActionResult Create()
    {
        if (!IsAuthenticated())
        {
            return RedirectToAction("Login", "Admin");
        }
        return View();
    }

    // Create: Handle the form submission to add a new staff member
    [HttpPost]
    public IActionResult Create(StaffMemeber staff)
    {
        if (!IsAuthenticated()) return RedirectToAction("Login", "Access");
        staff.Id = staffMembers.Count > 0 ? staffMembers.Max(s => s.Id) + 1 : 1;
        staffMembers.Add(staff);
        return RedirectToAction("Index");
    }

    // Update: Show the form to edit an existing staff member
    public IActionResult Edit(int id)
    {
        if (!IsAuthenticated()) return RedirectToAction("Login", "Access");
        var staff = staffMembers.FirstOrDefault(s => s.Id == id);
        if (staff == null) return NotFound();
        return View(staff);
    }

    // Update: Handle the form submission to update an existing staff member
    [HttpPost]
    public IActionResult Edit(int id, StaffMemeber updatedStaff)
    {
        if (!IsAuthenticated()) return RedirectToAction("Login", "Access");
        var staff = staffMembers.FirstOrDefault(s => s.Id == id);
        if (staff == null) return NotFound();
        staff.FullName = updatedStaff.FullName;
        staff.Email = updatedStaff.Email;
        staff.Position = updatedStaff.Position;
        staff.Unit = updatedStaff.Unit;
        return RedirectToAction("Index");
    }

    // Delete: Show the confirmation page to delete a staff member
    public IActionResult Delete(int id)
    {
        if (!IsAuthenticated()) return RedirectToAction("Login", "Access");
        var staff = staffMembers.FirstOrDefault(s => s.Id == id);
        if (staff == null) return NotFound();
        staffMembers.Remove(staff);
        return RedirectToAction("Index");
    }

}
