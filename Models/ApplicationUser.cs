using Microsoft.AspNetCore.Identity;

namespace BookStoreAPI.Models;

public class ApplicationUser : IdentityUser
{
    public string FullName { get; set; } = string.Empty;
}