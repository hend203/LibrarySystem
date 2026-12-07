using Microsoft.AspNetCore.Identity;

namespace LibrarySystem.Entities
{
    // مستخدم الـ Identity بتاع المشروع (قاعدة بيانات منفصلة عن قاعدة بيانات التطبيق)
    public class ApplicationUser : IdentityUser
    {
        public string FullName { get; set; } = string.Empty;
    }
}
