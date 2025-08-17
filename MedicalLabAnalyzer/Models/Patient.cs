using System;
using System.Collections.Generic;
using System.ComponentModel.DataAnnotations;
using System.ComponentModel.DataAnnotations.Schema;

namespace MedicalLabAnalyzer.Models
{
    public class Patient
    {
        [Key]
        [DatabaseGenerated(DatabaseGeneratedOption.Identity)]
        public int PatientId { get; set; }

        [Required]
        [StringLength(50)]
        [Display(Name = "الاسم الأول")]
        public string FirstName { get; set; } = string.Empty;

        [Required]
        [StringLength(50)]
        [Display(Name = "اسم العائلة")]
        public string LastName { get; set; } = string.Empty;

        [Display(Name = "الاسم الكامل")]
        [NotMapped]
        public string FullName => $"{FirstName} {LastName}";

        [Required]
        [StringLength(20)]
        [Display(Name = "رقم الهوية")]
        public string NationalId { get; set; } = string.Empty;

        [Required]
        [StringLength(20)]
        [Display(Name = "رقم الهاتف")]
        public string PhoneNumber { get; set; } = string.Empty;

        [Required]
        [EmailAddress]
        [Display(Name = "البريد الإلكتروني")]
        public string Email { get; set; } = string.Empty;

        [Required]
        [Display(Name = "تاريخ الميلاد")]
        public DateTime DateOfBirth { get; set; }

        [Required]
        [StringLength(20)]
        [Display(Name = "الجنس")]
        public string Gender { get; set; } = string.Empty;

        [Required]
        [StringLength(100)]
        [Display(Name = "العنوان")]
        public string Address { get; set; } = string.Empty;

        [Required]
        [StringLength(20)]
        [Display(Name = "الرقم الطبي")]
        public string MedicalRecordNumber { get; set; } = string.Empty;

        [Display(Name = "الصورة الشخصية")]
        public string? ProfileImage { get; set; }

        [Display(Name = "ملاحظات")]
        [StringLength(500)]
        public string? Notes { get; set; }

        [Display(Name = "تاريخ الإنشاء")]
        public DateTime CreatedAt { get; set; } = DateTime.Now;

        [Display(Name = "تم التحديث في")]
        public DateTime UpdatedAt { get; set; } = DateTime.Now;

        // Navigation properties
        public virtual ICollection<Exam> Exams { get; set; } = new List<Exam>();
    }
}
