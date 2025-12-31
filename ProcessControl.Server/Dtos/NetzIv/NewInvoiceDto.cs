using System.ComponentModel.DataAnnotations;

namespace ProcessControl.Server.Dtos.NetzIv
{
    public class NewInvoiceDto
    {
        [Required]
        public string SupNum { get; set; } = string.Empty;

        [Required]
        public string InvoiceNum { get; set; } = string.Empty;

        public DateTime? StartDate { get; set; }
    }
}