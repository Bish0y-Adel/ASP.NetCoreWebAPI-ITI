using Microsoft.AspNetCore.Identity;

namespace APIAouth.Entities
{
    public class AppUser: IdentityUser
    {
        public string FullName { get; set; }

        public int Age { get; set; }

        public string Address { get; set; }
    }
}
