using System;
using System.ComponentModel.DataAnnotations;
using System.ComponentModel.DataAnnotations.Schema;

namespace MedicalLabAnalyzer.Models
{
    public class CASAResult
    {
        [Key]
        [DatabaseGenerated(DatabaseGeneratedOption.Identity)]
        public int CASAResultId { get; set; }

        [Required]
        [Display(Name = "معرّف الفحص")]
        public int ExamId { get; set; }

        [ForeignKey("ExamId")]
        public virtual Exam? Exam { get; set; }

        [Required]
        [Display(Name = "إجمالي عدد الحيوانات المنوية")]
        public int TotalSpermCount { get; set; }

        [Required]
        [Display(Name = "الحيوانات المنوية المتحركة (%)")]
        public double MotilityPercentage { get; set; }

        [Required]
        [Display(Name = "الحيوانات المنوية المتحركة (عدد)")]
        public int MotileSpermCount { get; set; }

        [Required]
        [Display(Name = "الحيوانات المنوية الساكنة (%)")]
        public double ImmotilityPercentage { get; set; }

        [Required]
        [Display(Name = "الحيوانات المنوية الساكنة (عدد)")]
        public int ImmotileSpermCount { get; set; }

        [Required]
        [Display(Name = "الحيوانات المنوية الحية (%)")]
        public double VitalityPercentage { get; set; }

        [Required]
        [Display(Name = "الحيوانات المنوية الحية (عدد)")]
        public int VitalSpermCount { get; set; }

        [Required]
        [Display(Name = "الحيوانات المنوية الميتة (%)")]
        public double DeadPercentage { get; set; }

        [Required]
        [Display(Name = "الحيوانات المنوية الميتة (عدد)")]
        public int DeadSpermCount { get; set; }

        // CASA Motion Parameters
        [Display(Name = "VCL - سرعة المسار الخطي (μm/s)")]
        public double? VCL { get; set; }

        [Display(Name = "VSL - سرعة المسار الخطي المباشر (μm/s)")]
        public double? VSL { get; set; }

        [Display(Name = "VAP - سرعة المسار المتوسط (μm/s)")]
        public double? VAP { get; set; }

        [Display(Name = "LIN - الخطية (%)")]
        public double? LIN { get; set; }

        [Display(Name = "STR - الاستقامة (%)")]
        public double? STR { get; set; }

        [Display(Name = "WOB - التذبذب (%)")]
        public double? WOB { get; set; }

        [Display(Name = "BCF - تكرار التذبذب (Hz)")]
        public double? BCF { get; set; }

        [Display(Name = "MAD - الانحراف المتوسط (μm)")]
        public double? MAD { get; set; }

        [Display(Name = "ALH - ارتفاع الخطي المتوسط (μm)")]
        public double? ALH { get; set; }

        [Display(Name = "ELONG - الإطالة (%)")]
        public double? ELONG { get; set; }

        [Display(Name = "BCF - تكرار التذبذب (Hz)")]
        public double? TCF { get; set; }

        [Display(Name = "VAP - سرعة المسار المتوسط (μm/s)")]
        public double? VCL_Avg { get; set; }

        [Display(Name = "VSL - سرعة المسار الخطي المباشر (μm/s)")]
        public double? VSL_Avg { get; set; }

        [Display(Name = "VAP - سرعة المسار المتوسط (μm/s)")]
        public double? VAP_Avg { get; set; }

        [Display(Name = "LIN - الخطية (%)")]
        public double? LIN_Avg { get; set; }

        [Display(Name = "STR - الاستقامة (%)")]
        public double? STR_Avg { get; set; }

        [Display(Name = "WOB - التذبذب (%)")]
        public double? WOB_Avg { get; set; }

        [Display(Name = "BCF - تكرار التذبذب (Hz)")]
        public double? BCF_Avg { get; set; }

        [Display(Name = "MAD - الانحراف المتوسط (μm)")]
        public double? MAD_Avg { get; set; }

        [Display(Name = "ALH - ارتفاع الخطي المتوسط (μm)")]
        public double? ALH_Avg { get; set; }

        [Display(Name = "ELONG - الإطالة (%)")]
        public double? ELONG_Avg { get; set; }

        [Display(Name = "TCF - تكرار التذبذب (Hz)")]
        public double? TCF_Avg { get; set; }

        [Display(Name = "MOT% - نسبة الحركة (%)")]
        public double? MOT_Percentage { get; set; }

        [Display(Name = "Progressive - الحيوانات المتقدمة (%)")]
        public double? Progressive { get; set; }

        [Display(Name = "Non-progressive - الحيوانات غير المتقدمة (%)")]
        public double? NonProgressive { get; set; }

        [Display(Name = "Static - الحيوانات الساكنة (%)")]
        public double? Static { get; set; }

        [Display(Name = "Rapid - الحيوانات السريعة (%)")]
        public double? Rapid { get; set; }

        [Display(Name = "Slow - الحيوانات البطيئة (%)")]
        public double? Slow { get; set; }

        [Display(Name = "Hyperactivated - الحيوانات المفرطة النشاط (%)")]
        public double? Hyperactivated { get; set; }

        [Display(Name = "Normal - الحيوانات الطبيعية (%)")]
        public double? Normal { get; set; }

        [Display(Name = "Abnormal - الحيوانات الشاذة (%)")]
        public double? Abnormal { get; set; }

        [Display(Name = "Video File Path")]
        public string? VideoFilePath { get; set; }

        [Display(Name = "Analysis Date")]
        public DateTime AnalysisDate { get; set; } = DateTime.Now;

        [Display(Name = "Analyst")]
        public string? Analyst { get; set; }

        [Display(Name = "Notes")]
        [StringLength(1000)]
        public string? Notes { get; set; }

        [Display(Name = "AI Confidence Score")]
        public double? AIConfidenceScore { get; set; }

        [Display(Name = "Processing Time (ms)")]
        public long ProcessingTime { get; set; }

        [Display(Name = "Frame Count")]
        public int FrameCount { get; set; }

        [Display(Name = "FPS")]
        public double FPS { get; set; }
    }
}
