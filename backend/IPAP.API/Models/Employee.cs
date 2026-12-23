using IPAP.API.Models.Identity;

namespace IPAP.API.Models;

public class Employee
{
    public Guid Id { get; set; } = Guid.NewGuid();

    public string EmployeeNumber { get; set; } = string.Empty;

    public string FirstName { get; set; } = string.Empty;

    public string LastName { get; set; } = string.Empty;

    public string WorkEmail { get; set; } = string.Empty;

    public string? PhoneNumber { get; set; }

    public DateOnly DateOfJoining { get; set; }

    public DateOnly? DateOfLeaving { get; set; }

    public EmploymentStatus EmploymentStatus { get; set; }
        = EmploymentStatus.Active;

    public Guid DepartmentId { get; set; }

    public Department Department { get; set; } = null!;

    public Guid DesignationId { get; set; }

    public Designation Designation { get; set; } = null!;

    public Guid? ApplicationUserId { get; set; }

    public ApplicationUser? ApplicationUser { get; set; }

    public DateTime CreatedAtUtc { get; set; } = DateTime.UtcNow;

    public DateTime? UpdatedAtUtc { get; set; }
}
