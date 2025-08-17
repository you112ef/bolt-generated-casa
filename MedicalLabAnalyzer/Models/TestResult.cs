using System;
using System.ComponentModel.DataAnnotations;
using System.ComponentModel.DataAnnotations.Schema;

namespace MedicalLabAnalyzer.Models
{
    public class TestResult
    {
        [Key]
        [DatabaseGenerated(DatabaseGeneratedOption.Identity)]
        public int ResultId { get; set; }

        [Required]
        [Display(Name = "معرّف الفحص")]
        public int ExamId { get; set; }

        [ForeignKey("ExamId")]
        public virtual Exam? Exam { get; set; }

        [Required]
        [StringLength(100)]
        [Display(Name = "اسم الاختبار")]
        public string TestName { get; set; } = string.Empty;

        [Required]
        [StringLength(50)]
        [Display(Name = "الوحدة")]
        public string Unit { get; set; } = string.Empty;

        [Required]
        [Display(Name = "القيمة")]
        public decimal Value { get; set; }

        [Required]
        [StringLength(50)]
        [Display(Name = "المدى الطبيعي")]
        public string NormalRange { get; set; } = string.Empty;

        [Required]
        [StringLength(20)]
        [Display(Name = "الحالة")]
        public string Status { get; set; } = "Normal";

        [Display(Name = "الوصف")]
        [StringLength(500)]
        public string? Description { get; set; }

        [Display(Name = "المرجع")]
        [StringLength(100)]
        public string? Reference { get; set; }

        [Display(Name = "تاريخ النتيجة")]
        public DateTime ResultDate { get; set; } = DateTime.Now;

        [Display(Name = "معرف المستخدم")]
        public int? UserId { get; set; }
    }
}
