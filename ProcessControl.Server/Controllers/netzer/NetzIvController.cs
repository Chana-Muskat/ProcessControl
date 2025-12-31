using Azure.Core;
using Microsoft.AspNetCore.Mvc;
using Microsoft.EntityFrameworkCore;
using Mono.TextTemplating;
using Newtonsoft.Json;
using ProcessControl.Server.Data;
using ProcessControl.Server.Dtos.Common;
using ProcessControl.Server.Dtos.NetzIv;
using ProcessControl.Server.Models.Netzer;
using System.Collections.Generic;
using System.Linq;
using System.Threading.Tasks;
using System.Xml.Serialization;

namespace ProcessControl.Server.Controllers
{
    [Route("api/[controller]")]
    [ApiController]
    public class NetzIvController : ControllerBase
    {

        private readonly ApplicationDbContext _context;
        public NetzIvController(ApplicationDbContext context)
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

        // GET: api/<NetzIvController>
        [HttpGet]
        public IEnumerable<string> Get()
        {
            return new string[] { "חשבונית 1", "חשבונית 2" };

        }
        // GET: api/invoices
        [HttpGet("getInvoices")]
        public async Task<IActionResult> GetInvoices(
            [FromQuery] string? searchSupNum,
            [FromQuery] string? searchIvNum,
            [FromQuery] string? selectedDate,
            [FromQuery] string? selectedStatus,
            [FromQuery] int skip = 0,
            [FromQuery] int take = 30)
        {
            try
            {
                Console.WriteLine($"Received Request: skip={skip}, take={take}");
                var query = _context.NetzInvoices.Include(i => i.StatusIv).AsQueryable();

                if (!string.IsNullOrEmpty(searchSupNum))
                {
                    query = query.Where(i => i.SupNum != null && i.SupNum.Contains(searchSupNum));
                }

                if (!string.IsNullOrEmpty(searchIvNum))
                {
                    query = query.Where(i => i.InvoiceNum != null && i.InvoiceNum.Contains(searchIvNum));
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

                var invoices = await query
                   // .Where(i => i.Type == "I")
                    .OrderBy(i =>
                         i.StatusIvIdf == 3 ? 0 :
                         i.StatusIvIdf == 1 ? 1 :
                         2)
                    .ThenByDescending(i => i.StartDate)
                    .Skip(skip)
                    .Take(take)
                    .Select(i => new
                    {
                        InvoiceId = i.InvoiceId,
                        SupNum = i.SupNum,
                        InvoiceNum = i.InvoiceNum,
                        StartDate = i.StartDate,
                        StatusIvIdf = i.StatusIvIdf,
                        StatusIv = i.StatusIv,
                        StatusDescription = i.StatusIv != null ? i.StatusIv.SDes : "No status"
                    })
                    .ToListAsync();

                return Ok(invoices);
            }
            catch (Exception ex)
            {
                return BadRequest(ex.Message);
            }
        }

        [HttpGet("getIvStages/{invoiceId}/stages")]
        public async Task<ActionResult> GetInvoiceStages(int invoiceId)
        {
            var ivStages = await _context.NetzStagesPerIv
                .Include(s => s.Invoice)
                .Include(s => s.Stage)
                .Where(s => s.InvoiceIdf == invoiceId)
                .Select(s => new
                {
                    s.StageIvId,
                    s.InvoiceIdf,
                    s.StageIdf,
                    s.ResStatus,
                    s.UDate,
                    ErrDes = s.ErrDes != null ? s.ErrDes : "no error",
                    IvRequest = s.IvRequest != null ? s.IvRequest : "no request",
                    StageDes = s.Stage != null ? s.Stage.StageDes : "No stage"
                })
                .OrderBy(s => s.StageIdf)
                .ToListAsync();
            return Ok(ivStages);
        }

        [HttpPost("newInvoice")]
        public async Task<IActionResult> newInvoice([FromBody] NewInvoiceDto data)
        {
            if (!ModelState.IsValid)
                return BadRequest(ModelState);

            var invoice = new NetzInvoices
            {
                SupNum = data.SupNum,
                InvoiceNum = data.InvoiceNum,
                StartDate = data.StartDate,
                StatusIvIdf = 1 // סטטוס התחלתי
            };

            _context.NetzInvoices.Add(invoice);
            await _context.SaveChangesAsync(); // כאן נוצר InvoiceId

            //newStages
            var newStages = new List<NetzStagesPerIv>
             {
                new NetzStagesPerIv { InvoiceIdf = invoice.InvoiceId, StageIdf = 1, UDate = DateTime.UtcNow, ResStatus = "SUCCESS" },
                new NetzStagesPerIv { InvoiceIdf = invoice.InvoiceId, StageIdf = 2 },
                new NetzStagesPerIv { InvoiceIdf = invoice.InvoiceId, StageIdf = 3 },
                new NetzStagesPerIv { InvoiceIdf = invoice.InvoiceId, StageIdf = 4 }
      };

            _context.NetzStagesPerIv.AddRange(newStages);
            await _context.SaveChangesAsync();

            return Ok(new { message = "חשבונית נוספה בהצלחה", ivId = invoice.InvoiceId });
        }


        [HttpPost("updateInvoiceStages")]
        public async Task<IActionResult> updateInvoiceStages([FromBody] UpdateInvoiceStageDto data)
        {
            if (!ModelState.IsValid)
                return BadRequest(ModelState);

            var invoice = await _context.NetzInvoices
                   .Include(i => i.NetzStagesPerIv)
                   .FirstOrDefaultAsync(i => 
                   i.SupNum == data.SupNum && 
                   i.InvoiceNum == data.InvoiceNum);

            if (invoice == null)
                return NotFound("Invoice Not found");

            // שליפת שלב מתוך טבלת השלבים לפי StageNum ו-Type
            var stageDefinition = await _context.NetzStages
                .FirstOrDefaultAsync(s =>
                s.StageNum == data.StageNum &&
                    s.Type == "I");

            if (stageDefinition == null)
                return NotFound("Stage definition not found");

            // חיפוש השלב הרלוונטי במסד הנתונים
            var existingStage = await _context.NetzStagesPerIv
                .FirstOrDefaultAsync(s => 
                s.InvoiceIdf == invoice.InvoiceId &&
                s.StageIdf == stageDefinition.StageId);

            if (existingStage == null)
                return NotFound("Stage not found for this invoice");


            // עדכון הנתונים הקיימים
            existingStage.UDate = DateTime.UtcNow;  // עדכון תאריך
            existingStage.ResStatus = "SUCCESS";  // עדכון סטטוס

            // אם השלב הוא 2, עדכן את IvRequest, אחרת השאר אותו ללא שינוי
            if (data.StageNum == 2)
                existingStage.IvRequest = data.IvRequest;
            /* Change iv Status to final after the last stage */
            if (stageDefinition.IsFinal == "Y")
                invoice.StatusIvIdf = 2;

            await _context.SaveChangesAsync();

            return Ok(new { message = "Stage updated", updatedStage = existingStage });

        }


        [HttpPost("markAsDone")]
        public async Task<IActionResult> MarkAsDone([FromBody] MarkAsDoneDto data)
        {
            var invoice = await _context.NetzInvoices
                .FirstOrDefaultAsync(i => i.InvoiceId == data.Id);

            if (invoice == null)
                return NotFound("החשבונית לא קיימת");

            invoice.StatusIvIdf = 2;
            await _context.SaveChangesAsync();

            return Ok(new { message = "החשבונית עודכנה ל'הסתיים'" });
        }

    }
}
