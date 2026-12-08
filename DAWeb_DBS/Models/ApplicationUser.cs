using Microsoft.AspNetCore.Identity;
using Microsoft.Build.Framework;
namespace DAWeb_DBS.Models
{
    public class ApplicationUser : IdentityUser
    {
        [Required]
        public string? FullName { get; set; }
        public string? Phone { get; set; }
  
     
    }
}
