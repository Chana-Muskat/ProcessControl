using System.ComponentModel.DataAnnotations;

namespace ProcessControl.Server.Dtos.NetzCar
{
    public class UpdateCarStageDto
    {
        [Required]
        public string PartNum { get; set; } = string.Empty;

        [Required]
        public string CarNum { get; set; } = string.Empty;

        [Required]
        public string EmployeeNum { get; set; } = string.Empty;

        [Range(1, int.MaxValue)]
        public int StageNum { get; set; }

        public string? CarRequest { get; set; }
    }
}
