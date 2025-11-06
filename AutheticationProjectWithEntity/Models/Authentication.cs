using System.ComponentModel.DataAnnotations;
using System.ComponentModel.DataAnnotations.Schema;

namespace AutheticationProjectWithEntity.Models
{
    [Table("UserInfo")]
    public class Authentication
    {
        public int Id { get; set; }
        public string UserName { get; set; } = string.Empty;
        public bool IsDelete { get; set; }
        public bool IsActive { get; set; }
        public string Gmail { get; set; } = string.Empty;
        [Required]
        public string Password { get; set; } = string.Empty;
      //  [NotMapped] // if ConfirmPassword shouldn't be saved in DB
        public string ConfirmPassword { get; set; } = string.Empty;
    }
}
