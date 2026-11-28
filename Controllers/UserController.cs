
using Microsoft.AspNetCore.Mvc;
using TaskManagementSystem.DTOs.Users;
using TaskManagementSystem.Interfaces;

namespace TaskManagementSystem.Controllers;

public class UserController : Controller
{
    private readonly IUserService _userService;

    public UserController(IUserService userService)
    {
        _userService = userService;
    }

    // Get all users and search
    public async Task<IActionResult> Index(string? searchTerm = "Rahul")
    {
        var users = await _userService.GetAllAsync(searchTerm);

        ViewBag.SearchTerm = searchTerm;

        return View(users);
    }

    // Display create form
    [HttpGet]
    public IActionResult Create()
    {
        return View(new CreateUserRequest());
    }

    // Create user
    [HttpPost]
    [ValidateAntiForgeryToken]
    public async Task<IActionResult> Create(CreateUserRequest request)
    {
        if (!ModelState.IsValid)
            return View(request);

        try
        {
            await _userService.CreateAsync(request);

            TempData["Success"] = "User created successfully.";

            return RedirectToAction(nameof(Index));
        }
        catch (InvalidOperationException ex)
        {
            ModelState.AddModelError("Email", ex.Message);
            return View(request);
        }
    }

    // Display edit form
    [HttpGet]
    public async Task<IActionResult> Edit(int id)
    {
        var user = await _userService.GetByIdAsync(id);

        if (user == null)
            return NotFound();

        var request = new UpdateUserRequest
        {
            EmployeeId = user.EmployeeId,
            FullName = user.FullName,
            Email = user.Email,
            DateOfJoining = user.DateOfJoining,
            ActiveStatus = user.ActiveStatus,
            Address = user.Address
        };

        return View(request);
    }

    // Update user
    [HttpPost]
    [ValidateAntiForgeryToken]
    public async Task<IActionResult> Edit(
        int id, UpdateUserRequest request)
    {
        if (id != request.EmployeeId)
            return BadRequest();

        if (!ModelState.IsValid)
            return View(request);

        try
        {
            var updated = await _userService.UpdateAsync(request);

            if (!updated)
                return NotFound();

            TempData["Success"] = "User updated successfully.";

            return RedirectToAction(nameof(Index));
        }
        catch (InvalidOperationException ex)
        {
            ModelState.AddModelError("Email", ex.Message);
            return View(request);
        }
    }

    // Display delete confirmation
    [HttpGet]
    public async Task<IActionResult> Delete(int id)
    {
        var user = await _userService.GetByIdAsync(id);

        if (user == null)
            return NotFound();

        return View(user);
    }

    // Delete user
    [HttpPost, ActionName("Delete")]
    [ValidateAntiForgeryToken]
    public async Task<IActionResult> DeleteConfirmed(int id)
    {
        var result = await _userService.DeleteAsync(id);

        switch (result)
        {
            case 1:
                TempData["Success"] = "User deleted successfully.";
                break;

            case 2:
                TempData["Error"] =
                    "Cannot delete user because tasks are assigned to them.";
                break;

            default:
                return NotFound();
        }

        return RedirectToAction(nameof(Index));
    }
}
