using System.ComponentModel.DataAnnotations;
using System.ComponentModel.DataAnnotations.Schema;

public class StudentEnquiry
{
    [Key] // Primary Key
    [DatabaseGenerated(DatabaseGeneratedOption.Identity)] // Auto Increment
    public int EnquiryId { get; set; }

    // Basic Info
    public string EnquiryNo { get; set; }
    public string StudentName { get; set; }
    public string Mobile { get; set; }
    public string Email { get; set; }

    // Personal Info
    public string FatherName { get; set; }
    public string MotherName { get; set; }
    public string Gender { get; set; }
    public DateTime? DOB { get; set; }

    // Official Info
    public DateTime? EnquiryDate { get; set; }
    public string Source { get; set; }
    public string Status { get; set; }

    // Address
    public string Address { get; set; }
    public string City { get; set; }
    public string State { get; set; }
}