using System;
using System.Collections.Generic;
using System.ComponentModel.DataAnnotations;
using System.ComponentModel.DataAnnotations.Schema;

namespace MedicalLabAnalyzer.Models
{
    public class Exam
    {
        [Key]
        [DatabaseGenerated(DatabaseGeneratedOption.Identity)]
        public int ExamId { get; set; }

        [Required]
        [Display(Name = "معرّف المريض")]
        public int PatientId { get; set; }

        [ForeignKey("PatientId")]
        public virtual Patient? Patient { get; set; }

        [Required]
        [StringLength(100)]
        [Display(Name = "نوع الفحص")]
        public string ExamType { get; set; } = string.Empty;

        [Required]
        [Display(Name = "تاريخ الفحص")]
        public DateTime ExamDate { get; set; } = DateTime.Now;

        [Required]
        [StringLength(50)]
        [Display(Name = "الحالة")]
        public string Status { get; set; } = "Pending";

        [Display(Name = "النتيجة")]
        [StringLength(2000)]
        public string? Result { get; set; }

        [Display(Name = "التشخيص")]
        [StringLength(1000)]
        public string? Diagnosis { get; set; }

        [Display(Name = "ملاحظات الطبيب")]
        [StringLength(500)]
        public string? DoctorNotes { get; set; }

        [Display(Name = "اسم الطبيب المُحيل")]
        [StringLength(100)]
        public string? ReferringPhysician { get; set; }

        [Display(Name = "عاجل")]
        public bool IsUrgent { get; set; } = false;

        [Display(Name = "صائم")]
        public bool IsFasting { get; set; } = false;

        [Display(Name = "ملفات الفحص")]
        public virtual ICollection<ExamFile> ExamFiles { get; set; } = new List<ExamFile>();

        [Display(Name = "النتائج التفصيلية")]
        public virtual ICollection<TestResult> TestResults { get; set; } = new List<TestResult>();

        [Display(Name = "تاريخ الإنشاء")]
        public DateTime CreatedAt { get; set; } = DateTime.Now;

        [Display(Name = "تم التحديث في")]
        public DateTime UpdatedAt { get; set; } = DateTime.Now;
    }
}
