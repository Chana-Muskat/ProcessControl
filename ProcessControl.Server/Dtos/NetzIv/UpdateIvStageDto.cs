using System.ComponentModel.DataAnnotations;

namespace ProcessControl.Server.Dtos.NetzIv
{
    public class UpdateInvoiceStageDto
    {
        [Required]
        public string SupNum { get; set; } = string.Empty;

        [Required]
        public string InvoiceNum { get; set; } = string.Empty;

        [Range(1, int.MaxValue)]
        public int StageNum { get; set; }

        public string? IvRequest { get; set; }
    }
}
