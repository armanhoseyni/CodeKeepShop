using System.ComponentModel.DataAnnotations;

namespace CodeKeepShop.Models
{
    public class Roles
    {
        [Key]
        public int Id { get; set; }
        public string Title { get; set; }

        public ICollection<UserRoles> UserRoles { get; set; }
    }
}
