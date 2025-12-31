using Microsoft.Extensions.DependencyInjection;
using Microsoft.Extensions.Hosting;
using Microsoft.Extensions.Logging;
using ProcessControl.Server.Data;
using System;
using System.Linq;
using System.Threading;
using System.Threading.Tasks;
using Microsoft.EntityFrameworkCore;
using ProcessControl.Server.Models.Netzer;
using System.Text;

namespace ProcessControl.Server.Services
{
    public class NetzIvStatusBgService : BackgroundService
    {
        private readonly IServiceProvider _serviceProvider;
        private readonly ILogger<NetzIvStatusBgService> _logger;

        private readonly TimeSpan _delay = TimeSpan.FromHours(1); // כל שעה

        public NetzIvStatusBgService(IServiceProvider serviceProvider, ILogger<NetzIvStatusBgService> logger)
        {
            _serviceProvider = serviceProvider;
            _logger = logger;
        }

        protected override async Task ExecuteAsync(CancellationToken stoppingToken)
        {
            while (!stoppingToken.IsCancellationRequested)
            {
                await UpdateStatusesAsync();
                //await Task.Delay(_delay, stoppingToken);
                await Task.Delay(TimeSpan.FromMinutes(1), stoppingToken); // 1 דקה במקום שעה
            }
        }

        private async Task UpdateStatusesAsync()
        {
            using (var scope = _serviceProvider.CreateScope())
            {
                var db = scope.ServiceProvider.GetRequiredService<ApplicationDbContext>();

                var emailService = scope.ServiceProvider.GetRequiredService<EmailService>();

                // var weekAgo = DateTime.Now.AddDays(-30);
                var now = DateTime.Now;
                var stuckInStage1Limit = now.AddDays(-20);
                var stuckOtherStagesLimit = now.AddDays(-2);

                // Stage 1 stuck over 20 days
                var stuckStage1 = await GetStuckStages(db, 1, 2, stuckInStage1Limit);
                //var stuckStage1 = await db.NetzStagesPerIv
                //    .Include(s => s.Invoice)
                //    .Where(s => s.StageIdf == 1 &&
                //                s.UDate < stuckInStage1Limit &&
                //                s.Invoice.StatusIvIdf == 1)
                //    .ToListAsync();

                // Stage 2 (and stage 3 doesn't exist yet) stuck over 2 days
                var stuckStage2 = await GetStuckStages(db, 2, 3, stuckOtherStagesLimit);
                //var stuckStage2 = await db.NetzStagesPerIv
                //    .Include(s => s.Invoice)
                //    .Where(s => s.StageIdf == 2 &&
                //                s.UDate < stuckOtherStagesLimit &&
                //                s.Invoice.StatusIvIdf == 1 &&
                //                 !db.NetzStagesPerIv.Any(next => next.InvoiceIdf == s.InvoiceIdf && next.StageIdf == 3) )
                //    .ToListAsync();

                // Stage 3 (and stage 4 doesn't exist yet) stuck over 2 days
                var stuckStage3 = await GetStuckStages(db, 3, 4, stuckOtherStagesLimit);
                //var stuckStage3 = await db.NetzStagesPerIv
                //    .Include(s => s.Invoice)
                //    .Where(s => s.StageIdf == 3 &&
                //                s.UDate < stuckOtherStagesLimit &&
                //                s.Invoice.StatusIvIdf == 1 &&
                //                 !db.NetzStagesPerIv.Any(next => next.InvoiceIdf == s.InvoiceIdf && next.StageIdf == 4))
                //    .ToListAsync();


                // Combine all stuck
                var allStuckStages = stuckStage1.Concat(stuckStage2).Concat(stuckStage3).ToList();

                if (!allStuckStages.Any())
                {
                    _logger.LogInformation("No stuck invoices found.");
                    return;
                }

                // Update invoice status to error
                foreach (var stage in allStuckStages)
                {
                    if (stage.Invoice == null) continue;

                    stage.Invoice.StatusIvIdf = 3;// סטטוס שגיאה
                    _logger.LogInformation($"עודכנה חשבונית לסטטוס שגיאה (ID: {stage.Invoice.InvoiceNum})");
                }

                string emailBody = BuildEmailBody(allStuckStages.Select(s => (s.Invoice, s)).ToList());

                try
                {
                    await emailService.SendEmailAsync(
                        "dinawa@npa.org.il", // כתובת אליה נשלח
                        "דוח יומי: חשבוניות שעברו לשגיאה",
                        emailBody
                    );

                    _logger.LogInformation($"Email sent with {allStuckStages.Count} stuck invoices.");
                }
                catch (Exception ex)
                {
                    _logger.LogError(ex, "Error sending stuck invoice report.");
                }
                await db.SaveChangesAsync();
            }
        }



        private async Task<List<NetzStagesPerIv>> GetStuckStages(ApplicationDbContext db, int stageId, int nextStageId, DateTime limitDate)
        {
            return await db.NetzStagesPerIv
                .Include(s => s.Invoice)
                .Include(s => s.Stage)
                .Where(s =>
                    s.StageIdf == stageId &&
                    s.UDate < limitDate &&
                    s.Invoice != null &&
                    s.Invoice.StatusIvIdf == 1 &&
                    !db.NetzStagesPerIv.Any(n =>
                        n.InvoiceIdf == s.InvoiceIdf &&
                        n.StageIdf == nextStageId))
                .ToListAsync();
        }

        private string BuildEmailBody(List<(NetzInvoices Invoice, NetzStagesPerIv StuckStage)> stuckInvoices)
        {

            var sb = new StringBuilder();
            sb.Append(@"
             <div style='direction: rtl; font-family: Arial, sans-serif;'>
                <h2 style='color: #f44336;'>דוח יומי: חשבוניות תקועות בשלבים</h2>
                <p>התאריך: " + DateTime.Now.ToString("dd/MM/yyyy HH:mm") + @"</p>
                <table border='1' cellpadding='5' cellspacing='0' style='border-collapse: collapse; width: 100%; text-align: right;'>
                   <thead style='background-color: #f44336; color: white;'>
                      <tr>
                        <th>ספק</th>
                        <th>חשבונית</th>
                        <th>תאריך התחלה</th>
                        <th>שלב תקוע</th>
                        <th>תיאור שלב</th>
                     </tr>
                   </thead>
                   <tbody>");



            foreach (var (invoice, stage) in stuckInvoices)
            {
                sb.Append($@"
                <tr>
                  <td>{invoice.SupNum ?? ""}</td>
                  <td>{invoice.InvoiceNum ?? ""}</td>
                  <td>{invoice.StartDate?.ToString("dd/MM/yyyy") ?? ""}</td>
                  <td>{(stage.Stage == null ? "לא ידוע" : stage.Stage.StageNum)}</td>
                  <td>{stage.Stage?.StageDes ?? "לא ידוע"}</td>
                </tr>");
            }

            sb.Append(@"
                    </tbody>
                </table>
                <p>אנא טפלו בחשבוניות אלו בהקדם.</p>
            </div>");

            return sb.ToString();
        }


    }
}

