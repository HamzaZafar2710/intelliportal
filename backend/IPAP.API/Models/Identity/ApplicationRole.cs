using Microsoft.AspNetCore.Identity;
using IPAP.API.Models.Authorization;

namespace IPAP.API.Models.Identity;

public class ApplicationRole : IdentityRole<Guid>
{
    public string? Description { get; set; }

    public bool IsSystemRole { get; set; }

    public ICollection<RolePermission> RolePermissions { get; set; }
        = new List<RolePermission>();
}
