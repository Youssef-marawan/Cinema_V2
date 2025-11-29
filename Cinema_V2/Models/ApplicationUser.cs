using Microsoft.AspNetCore.Identity;

namespace Cinema_V2.Models
{
    public class ApplicationUser : IdentityUser
    {
       public  string Name { get; set; } = string.Empty;
       public  string? Address { get; set; }
    }
}
