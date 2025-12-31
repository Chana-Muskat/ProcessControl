using System;
using System.ComponentModel.DataAnnotations;

namespace ProcessControl.Server.Dtos.NetzCar
{
    public class NewCarDto
    {
        [Required]
        public string PartNum { get; set; } = string.Empty;

        [Required]
        public string CarNum { get; set; } = string.Empty;

        [Required]
        public string EmployeeNum { get; set; } = string.Empty;

        [Required]
        public string NetzTrxNum { get; set; } = string.Empty;

        public DateTime? StartDate { get; set; }
    }
}
