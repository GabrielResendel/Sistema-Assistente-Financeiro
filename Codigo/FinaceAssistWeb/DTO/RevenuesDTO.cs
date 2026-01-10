using FinaceAssistWeb.Models;
using System.ComponentModel.DataAnnotations;
using System.ComponentModel.DataAnnotations.Schema;

namespace FinaceAssistWeb.DTO
{
    public class RevenuesDTO
    {
        public int Id { get; set; }
        public int UserId { get; set; }
        public int CategoryId { get; set; }
        public decimal Value { get; set; }
        public string TypeEntry { get; set; }
        public DateTime Date { get; set; }
        public string Description { get; set; }
    }
}
