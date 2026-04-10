using System.ComponentModel.DataAnnotations;

namespace P7CreateRestApi.DTOs
{
    public class TradeCreateDTO
    {
        [Required(ErrorMessage = "Le compte est obligatoire.")]
        public string Account { get; set; }

        [Required(ErrorMessage = "Le type de compte est obligatoire.")]
        public string AccountType { get; set; }

        public double? BuyQuantity { get; set; }
        public double? SellQuantity { get; set; }
        public double? BuyPrice { get; set; }
        public double? SellPrice { get; set; }
        public DateTime? TradeDate { get; set; }
        public string? TradeSecurity { get; set; }
        public string? TradeStatus { get; set; }
        public string? Trader { get; set; }
        public string? Benchmark { get; set; }
        public string? Book { get; set; }
        public string? DealName { get; set; }
        public string? DealType { get; set; }
        public string? SourceListId { get; set; }
        public string? Side { get; set; }
    }
}