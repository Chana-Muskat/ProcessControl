using ProcessControl.Server.Models.Ramdor;
using System.ComponentModel.DataAnnotations;

namespace ProcessControl.Server.Models.Netzer
{
    public class NetzStages
    {
        [Key]
        public int StageId { get; set; } // Primary Key

        //Additional fields
        public int StageNum { get; set; }       
        public string? StageDes { get; set; }  
        public string? Operator { get; set; }
        public string? Type { get; set; }
        public string? IsFinal { get; set; }    

        //Navigation Property
        public virtual ICollection<NetzStagesPerIv> NetzStagesPerIv { get; set; }
        public virtual ICollection<NetzStagesPerCar> NetzStagesPerCar { get; set; }

        public NetzStages()
        {
            NetzStagesPerIv = new HashSet<NetzStagesPerIv>(); // כדי למנוע NullReference
            NetzStagesPerCar = new HashSet<NetzStagesPerCar>(); // כדי למנוע NullReference
        }
    }
}