using Azure.Core;
using Microsoft.AspNetCore.Mvc;
using Microsoft.EntityFrameworkCore;
using Newtonsoft.Json;
using ProcessControl.Server.Data;
using ProcessControl.Server.Dtos.Common;
using ProcessControl.Server.Dtos.NetzCar;
using ProcessControl.Server.Models.Netzer;
using System.Collections.Generic;
using System.Linq;
using System.Threading.Tasks;
using System.Xml.Serialization;

namespace ProcessControl.Server.Controllers
{
    [Route("api/[controller]")]
    [ApiController]
    public class NetzCarController : ControllerBase
    {

        private readonly ApplicationDbContext _context;
        public NetzCarController(ApplicationDbContext context)
        {
            _context = context;
        }

        [HttpGet("test-connection")]
        public IActionResult TestConnection()
        {
            try
            {

                using (var connection = _context.Database.GetDbConnection())
                {
                    connection.Open();
                    return Ok("✅ חיבור לדטה-בייס עובד תקין!");
                }
            }
            catch (Exception ex)
            {
                return StatusCode(500, $"❌ שגיאה בחיבור: {ex.Message}");
            }
        }

        // GET: api/<NetzCarController>
        [HttpGet]
        public IEnumerable<string> Get()
        {
            return new string[] { "רכב 1", "רכב 2" };

        }
        // GET: api
        [HttpGet("getCars")]
        public async Task<IActionResult> getCars(
            [FromQuery] string? searchCarNum,
            [FromQuery] string? searchEmplNum,
            [FromQuery] string? selectedDate,
            [FromQuery] string? selectedStatus,
            [FromQuery] int skip = 0,
            [FromQuery] int take = 30)
        {
            try
            {
                Console.WriteLine($"Received Request: skip={skip}, take={take}");
                var query = _context.NetzCars.Include(c => c.StatusIv).AsQueryable();

                if (!string.IsNullOrEmpty(searchCarNum))
                {
                    query = query.Where(c => c.CarNum != null && c.CarNum.Contains(searchCarNum));
                }

                if (!string.IsNullOrEmpty(searchEmplNum))
                {
                    query = query.Where(c => c.EmployeeNum != null && c.EmployeeNum.Contains(searchEmplNum));
                }


                if (!string.IsNullOrEmpty(selectedDate))
                {
                    DateTime dateFilter = DateTime.Parse(selectedDate);
                    query = query.Where(i => i.StartDate.HasValue && i.StartDate.Value.Date == dateFilter.Date);
                }

                if (!string.IsNullOrEmpty(selectedStatus))
                {
                    query = query.Where(i => i.StatusIv != null && i.StatusIv.SDes == selectedStatus);
                }

                var cars = await query
                    // .Where(i => i.Type == "I")
                    .OrderBy(c =>
                         c.StatusIvIdf == 3 ? 0 :
                         c.StatusIvIdf == 1 ? 1 :
                         2)
                    .ThenByDescending(c => c.StartDate)
                    .Skip(skip)
                    .Take(take)
                    .Select(c => new
                    {
                        CarId = c.CarId,
                        PartNum = c.PartNum,
                        CarNum = c.CarNum,
                        EmployeeNum = c.EmployeeNum,
                        NetzTrxNum = c.NetzTrxNum,
                        StartDate = c.StartDate,
                        StatusIvIdf = c.StatusIvIdf,
                        StatusIv = c.StatusIv,
                        StatusDescription = c.StatusIv != null ? c.StatusIv.SDes : "No status"
                    })
                    .ToListAsync();

                return Ok(cars);
            }
            catch (Exception ex)
            {
                return BadRequest(ex.Message);
            }
        }

        [HttpGet("getCarStages/{carId}/stages")]
        public async Task<ActionResult> GetCarStages(int carId)
        {
            Console.WriteLine($"Fetching stages for Car ID: {carId}");
            var carStages = await _context.NetzStagesPerCar
                .Include(s => s.Car)
                .Include(s => s.Stage)
                .Where(s => s.CarIdf == carId)
                .Select(s => new
                {
                    s.StageCarId,
                    s.CarIdf,
                    s.StageIdf,
                    s.ResStatus,
                    s.UDate,
                    ErrDes = s.ErrDes != null ? s.ErrDes : "no error",
                    CarRequest = s.CarRequest != null ? s.CarRequest : "no request",
                    StageDes = s.Stage != null ? s.Stage.StageDes : "No stage"
                })
                .OrderBy(s => s.StageIdf)
                .ToListAsync();
            return Ok(carStages);
        }



        [HttpPost("newCar")]
        public async Task<IActionResult> NewCar([FromBody] NewCarDto data)
        {
            if (!ModelState.IsValid)
                return BadRequest(ModelState);

            var car = new NetzCars
            {
                PartNum = data.PartNum,
                CarNum = data.CarNum,
                EmployeeNum = data.EmployeeNum,
                NetzTrxNum = data.NetzTrxNum,
                StartDate = data.StartDate,
                StatusIvIdf = 1
            };

            _context.NetzCars.Add(car);
            await _context.SaveChangesAsync(); // מקבל CarId

            var newStages = new List<NetzStagesPerCar>
    {
        new NetzStagesPerCar { CarIdf = car.CarId, StageIdf = 5, UDate = DateTime.UtcNow, ResStatus = "SUCCESS" },
        new NetzStagesPerCar { CarIdf = car.CarId, StageIdf = 6 },
        new NetzStagesPerCar { CarIdf = car.CarId, StageIdf = 7 }
    };

            _context.NetzStagesPerCar.AddRange(newStages);
            await _context.SaveChangesAsync();

            return Ok(new { message = "רכב נוסף בהצלחה", carId = car.CarId });
        }


        [HttpPost("updateCarStages")]
        public async Task<IActionResult> UpdateCarStages([FromBody] UpdateCarStageDto data)
        {
            if (!ModelState.IsValid)
                return BadRequest(ModelState);

            var car = await _context.NetzCars
                .Include(c => c.NetzStagesPerCar)
                .FirstOrDefaultAsync(c =>
                    c.PartNum == data.PartNum &&
                    c.CarNum == data.CarNum &&
                    c.EmployeeNum == data.EmployeeNum);

            if (car == null)
                return NotFound("Car not found");

            var stageDefinition = await _context.NetzStages
                .FirstOrDefaultAsync(s => 
                    s.StageNum == data.StageNum && 
                    s.Type == "C");

            if (stageDefinition == null)
                return NotFound("Stage definition not found");

            var existingStage = await _context.NetzStagesPerCar
                .FirstOrDefaultAsync(s =>
                    s.CarIdf == car.CarId &&
                    s.StageIdf == stageDefinition.StageId);

            if (existingStage == null)
                return NotFound("Stage not found for this car");

            existingStage.UDate = DateTime.UtcNow;
            existingStage.ResStatus = "SUCCESS";

            if (data.StageNum == 2)
                existingStage.CarRequest = data.CarRequest;

            if (stageDefinition.IsFinal == "Y")
                car.StatusIvIdf = 2;

            await _context.SaveChangesAsync();

            return Ok(new { message = "Stage updated", updatedStage = existingStage });
        }



        [HttpPost("markAsDone")]
        public async Task<IActionResult> MarkAsDone([FromBody] MarkAsDoneDto data)
        {
            var car = await _context.NetzCars
                .FirstOrDefaultAsync(c => c.CarId == data.Id);

            if (car == null)
                return NotFound("הרכב לא קיים");

            car.StatusIvIdf = 2;
            await _context.SaveChangesAsync();

            return Ok(new { message = "הרכב עודכן ל'הסתיים'" });
        }


    }
}
