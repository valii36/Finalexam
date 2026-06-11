using Microsoft.AspNetCore.Identity;
using System.ComponentModel.DataAnnotations;

namespace FinalTask100.Models
{
    public class AppUser : IdentityUser
    {
        [Required]
        public string UserName { get; set; }
        public string FullName { get; internal set; }
    }
}
