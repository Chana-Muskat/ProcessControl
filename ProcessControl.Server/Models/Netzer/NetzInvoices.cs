using System.ComponentModel.DataAnnotations;


namespace ProcessControl.Server.Models.Netzer
{
    public class NetzInvoices
    {
    [Key]
    public int InvoiceId { get; set; }  // Primary Key

    // Additional fields
    public string? SupNum { get; set; }
    public string? InvoiceNum { get; set; }
    public DateTime? StartDate { get; set; }
      
    // Foreign Keys
    public int? StatusIvIdf { get; set; }

    //Navigation Property
    public virtual StatusIv? StatusIv { get; set; }
    public virtual ICollection<NetzStagesPerIv>? NetzStagesPerIv { get; set; }

        public NetzInvoices()
        {
            NetzStagesPerIv = new HashSet<NetzStagesPerIv>(); // אתחול אוסף כדי למנוע NullReference
        }
    }
}
