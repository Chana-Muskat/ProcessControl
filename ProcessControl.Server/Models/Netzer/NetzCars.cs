using System.ComponentModel.DataAnnotations;


namespace ProcessControl.Server.Models.Netzer
{
    public class NetzCars
    {
        [Key]
        public int CarId { get; set; }

        // Additional fields
        public string? PartNum { get; set; }
        public string? CarNum { get; set; }
        public string? EmployeeNum { get; set; }
        public string? NetzTrxNum { get; set; }
        public DateTime? StartDate { get; set; }

        // Foreign Keys
        public int? StatusIvIdf { get; set; }

        //Navigation Property
        public virtual StatusIv? StatusIv { get; set; }
        public virtual ICollection<NetzStagesPerCar>? NetzStagesPerCar { get; set; }

        public NetzCars()
        {
            NetzStagesPerCar = new HashSet<NetzStagesPerCar>(); // אתחול אוסף כדי למנוע NullReference
        }
    }
}