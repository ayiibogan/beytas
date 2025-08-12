using Microsoft.AspNetCore.Identity;

namespace AspnetCoreMvcFull.Models.Entities
{
  public class ApplicationUser : IdentityUser
  {
    public string? FirstName { get; set; }
    public string? LastName { get; set; }
    public DateTime CreatedDate { get; set; } = DateTime.Now;
    public bool IsActive { get; set; } = true;
  }
}
