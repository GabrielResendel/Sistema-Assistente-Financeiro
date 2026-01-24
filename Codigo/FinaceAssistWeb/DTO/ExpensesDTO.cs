namespace FinaceAssistWeb.DTO
{
    public class ExpensesDTO
    {
        public int UserId { get; set; }
        public int CategoryId { get; set; }
        public decimal Value { get; set; }
        public string TypeExit { get; set; }
        public DateTime Date { get; set; }
        public string? Description { get; set; }
    }
}
