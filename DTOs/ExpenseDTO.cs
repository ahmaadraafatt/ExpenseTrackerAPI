using ExpenseTrackerAPI.Entities;
using System.ComponentModel.DataAnnotations;

namespace ExpenseTrackerAPI.DTOs
{
    public class ExpenseDTO
    {
        [Required, MaxLength(100)]
        public string Title { get; set; }
        [Range(0.01, double.MaxValue, ErrorMessage = "Amount must be a positive value.")]
        public decimal Amount { get; set; }
        public string? Description { get; set; }
        [EnumDataType(typeof(ExpenseCategory), ErrorMessage = "Invalid expense category.")]
        public ExpenseCategory Category { get; set; }
        [Required]
        public DateTime? Date { get; set; }
    }
}
