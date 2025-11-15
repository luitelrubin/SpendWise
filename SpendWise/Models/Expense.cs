using System.ComponentModel.DataAnnotations;
using System.ComponentModel.DataAnnotations.Schema;

namespace SpendWise.Models;

public class Expense
{
    [Key]
    [DatabaseGenerated(DatabaseGeneratedOption.Identity)]
    public int Id { get; set; }
    [Required]
    public string Description { get; set; } = null!;
    [Required]
    [Range(0.1, double.MaxValue, ErrorMessage = "Amount must be a positive number")]
    public double Amount { get; set; }
    [Required]
    public string Category { get; set; } = null!;
    [Required]
    public DateTime Date { get; set; } = DateTime.Now;
    [Required]
    public string UserId { get; set; } = null!;
}