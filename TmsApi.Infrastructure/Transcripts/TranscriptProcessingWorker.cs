// using Microsoft.Extensions.Hosting;
// using Microsoft.Extensions.Logging;
// using TmsApi.Application.Transcripts;

// namespace TmsApi.Infrastructure.Transcripts;

// public class TranscriptProcessingWorker : BackgroundService
// {
//     private readonly ITranscriptQueue _queue;
//     private readonly ITranscriptStatusStore _statusStore;
//     private readonly ILogger<TranscriptProcessingWorker> _logger;

//     public TranscriptProcessingWorker(
//         ITranscriptQueue queue,
//         ITranscriptStatusStore statusStore,
//         ILogger<TranscriptProcessingWorker> logger)
//     {
//         _queue = queue;
//         _statusStore = statusStore;
//         _logger = logger;
//     }

//     protected override async Task ExecuteAsync(CancellationToken stoppingToken)
//     {
//         while (!stoppingToken.IsCancellationRequested)
//         {
//             var request = await _queue.DequeueAsync(stoppingToken);
//             var reportId = request.ReportId!;

//             try
//             {
//                 await _statusStore.MarkProcessingAsync(reportId, stoppingToken);
//                 _logger.LogInformation("Processing transcript report {ReportId}...", reportId);

//                 // Simulate report generation workload (10s)
//                 await Task.Delay(10000, stoppingToken);

//                 var downloadUrl = $"/api/v2/transcripts/downloads/{reportId}.pdf";
//                 await _statusStore.MarkReadyAsync(reportId, downloadUrl, stoppingToken);

//                 _logger.LogInformation("Transcript report {ReportId} completed.", reportId);
//             }
//             catch (Exception ex)
//             {
//                 _logger.LogError(ex, "Failed generating transcript report {ReportId}.", reportId);
//                 await _statusStore.MarkFailedAsync(reportId, ex.Message, stoppingToken);
//             }
//         }
//     }
// }