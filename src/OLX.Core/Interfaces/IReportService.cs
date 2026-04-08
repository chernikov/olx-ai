using OLX.Core.DTOs;

namespace OLX.Core.Interfaces;

public interface IReportService
{
    Task<ReportResultDto> GenerateAsync(ReportRequestDto request, CancellationToken ct = default);
}
