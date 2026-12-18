using System.ComponentModel.DataAnnotations;

namespace CodeKeepShop.Models
{
    public class UserRoles
    {
        [Key]
        public int Id { get; set; }
        
       
        public Users Users { get; set; }


        public Roles Roles { get; set; }

    }
}
