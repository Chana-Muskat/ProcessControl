using System.ComponentModel.DataAnnotations;

namespace ProcessControl.Server.Models.Netzer
{
    public class NetzStagesPerIv
    {
        [Key]
        public int StageIvId { get; set; } // Primary Key

        // Additional fields
        public string? ResStatus { get; set; }
        public DateTime? UDate { get; set; }
        public string? ErrDes { get; set; }
        public string? IvRequest { get; set; }

        // Foreign Keys
        public int InvoiceIdf { get; set; }
        public int StageIdf { get; set; }

        // Navigation Properties
        public virtual NetzStages? Stage { get; set; }
        public virtual NetzInvoices? Invoice { get; set; }

        public NetzStagesPerIv() { }

    }
}