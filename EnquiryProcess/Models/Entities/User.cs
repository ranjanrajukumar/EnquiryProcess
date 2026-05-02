using System;

namespace EnquiryProcess.Models.Entities
{
    public class User
    {
        public int UserId { get; set; }

        public string? UserName { get; set; }
        public string? Password { get; set; }

        public int? MasterID { get; set; }
        public int? RoleID { get; set; }

        public bool? IsAdmin { get; set; }

        public string? Category { get; set; }
        public string? Email { get; set; }
        public string? MobileNo { get; set; }
        public string? FullName { get; set; }
        public string? ProfileImage { get; set; }

        public DateTime? LastLogin { get; set; }
        public int? LoginAttempts { get; set; }

        public bool? IsLocked { get; set; }

        public int? CreatedBy { get; set; }
        public int? UpdatedBy { get; set; }

        public string? IPAddress { get; set; }

        public string? UserType { get; set; }
        public string? Gender { get; set; }

        public bool? Status { get; set; }

        public bool? AuthAdd { get; set; }
        public bool? AuthLstEdt { get; set; }
        public bool? AuthDel { get; set; }

        public DateTime? AddOnDt { get; set; }
        public DateTime? EditOnDt { get; set; }
        public DateTime? DelOnDt { get; set; }

        public bool? DelStatus { get; set; }
    }
}