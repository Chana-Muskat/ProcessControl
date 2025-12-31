
using System.ComponentModel.DataAnnotations;

namespace ProcessControl.Server.Models.Netzer
{
    public class NetzStagesPerCar
    {
        [Key]
        public int StageCarId { get; set; } // Primary Key

        // Additional fields
        public string? ResStatus { get; set; }
        public DateTime? UDate { get; set; }
        public string? ErrDes { get; set; }
        public string? CarRequest { get; set; }

        // Foreign Keys
        public int CarIdf { get; set; }
        public int StageIdf { get; set; }

        // Navigation Properties
        public virtual NetzStages? Stage { get; set; }
        public virtual NetzCars? Car { get; set; }

        public NetzStagesPerCar() { }

    }
}