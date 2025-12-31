using Newtonsoft.Json;
using ProcessControl.Server.Models.Ramdor;
using ProcessControl.Server.Models.Netzer;
using System.ComponentModel.DataAnnotations;
using System.Text.Json.Serialization;
using JsonIgnoreAttribute = System.Text.Json.Serialization.JsonIgnoreAttribute;

namespace ProcessControl.Server.Models
{
    public class StatusIv
    {

        [Key]
        public int StatusIvId { get; set; }

        public int? SCode { get; set; }
        public string? SDes { get; set; }

        //Navigation Ramdor
        public virtual ICollection<RamInvoices>? RamInvoice { get; set; }
        public virtual ICollection<RamOrders>? RamOrder { get; set; }

        //Navigation Netzer
        public virtual ICollection<NetzInvoices>? NetzInvoices { get; set; }
        public virtual ICollection<NetzCars>? NetzCars { get; set; }

        //public StatusIv(int statusIvId, int sCode, string sDes)
        //{
        //    StatusIvId = statusIvId;
        //    SCode = sCode;
        //    SDes = sDes;
        //}
        //public StatusIv() { }

        public StatusIv()
        {
            RamInvoice = new HashSet<RamInvoices>();
            RamOrder = new HashSet<RamOrders>();
            NetzInvoices = new HashSet<NetzInvoices>();
            NetzCars = new HashSet<NetzCars>();
        }
    }
    }

