using AssetManagement_FrontEnd.Models;
namespace AssetManagement_FrontEnd.Services.Report;

public interface IReportService
{
    Task<List<AnalyticsReport>> GetCategoryAnalyticsAsync();
    Task<List<AnalyticsReport>> GetDepartmentAnalyticsAsync();
    Task<List<AnalyticsReport>> GetStatusAnalyticsAsync();
    Task<FluctuationReport> GetFluctuationReportAsync(DateTime? fromDate, DateTime? toDate);
    
 }
