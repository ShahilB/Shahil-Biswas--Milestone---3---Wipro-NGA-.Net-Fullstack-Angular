using System.Collections.Generic;

namespace RoleBasedProductApp.Models
{
    public class DashboardViewModel
    {
        public string Email { get; set; }
        public string UserName { get; set; }
        public IEnumerable<string> Roles { get; set; }
    }
}
