using System.ComponentModel.DataAnnotations;

namespace CodeKeepShop.Models;

public class Users
{
    [Key]
    public int Id { get; set; }

    public string Name { get; set; }

    public string LastName { get; set; }

    public string Username { get; set; }


    public string Password { get; set; }

    public DateTime LastLogin { get; set; }

    public ICollection<UserRoles> UserRoles { get; set; }

}
