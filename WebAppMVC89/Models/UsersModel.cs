using System.ComponentModel.DataAnnotations;

namespace WebAppMVC89.Models
{
    public class UsersModel
    {
        [Key]  // define id is a pk and auto increment
        public int ID { get; set; }  // manulayy auto increment
        public string Name { get; set; }
        public string Email { get; set; }
        public string Password { get; set; }
        public DateTime Dob { get; set; }
        public string Address { get; set; }
        public int Age { get; set; }


    }
}
