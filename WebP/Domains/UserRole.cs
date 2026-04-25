namespace WebP.Domains
{
    public class UserRole : EntityBase
    {
        public User? User { get; set; }
        public Role? Role { get; set; }
    }
}
