using System.ComponentModel.DataAnnotations;
using System.ComponentModel.DataAnnotations.Schema;

namespace DAL
{
    [Table("tblUsers")] // Ánh xạ vào bảng tblUsers bạn đã có ở Lab 2
    public class User
    {
        [Key]
        public int UserID { get; set; } // Khóa chính tự tăng
        public string Username { get; set; }
        public string Password { get; set; }
    }
}