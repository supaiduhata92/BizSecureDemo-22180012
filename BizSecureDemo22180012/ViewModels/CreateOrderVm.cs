using System.ComponentModel.DataAnnotations;

namespace BizSecureDemo22180012.ViewModels
{
    public class CreateOrderVm
    {
        [Required, MaxLength(80)]
        public string Title { get; set; } = string.Empty;
        [Required]
        public decimal Amount { get; set; }

    }
}
