using Microsoft.AspNetCore.Server.HttpSys;

namespace CodeKeepShop.DTO
{
    public class RegisterDTO
    {

        public string name { get; set; }
        public string lastname { get; set; }
        
        public string Password { get; set; }

        public string UserName { get; set; }
    }
}
