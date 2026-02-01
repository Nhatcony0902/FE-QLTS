using System.Net.Http.Json;
using AssetManagement_FrontEnd.Models;

namespace AssetManagement_FrontEnd.Services.Report;
public class ReportService : IReportService
{
    private readonly HttpClient _httpClient;

    public ReportService(HttpClient httpClient)
    {
        _httpClient = httpClient;
    }

    public async Task<List<AnalyticsReport>> GetCategoryAnalyticsAsync()
    {
        return await _httpClient.GetFromJsonAsync<List<AnalyticsReport>>("api/Report/Category-Analytics")
               ?? new List<AnalyticsReport>();
    }

    public async Task<List<AnalyticsReport>> GetDepartmentAnalyticsAsync()
    {
        return await _httpClient.GetFromJsonAsync<List<AnalyticsReport>>("api/Report/Department-Analytics")
               ?? new List<AnalyticsReport>();
    }

    public async Task<List<AnalyticsReport>> GetStatusAnalyticsAsync()
    {
        return await _httpClient.GetFromJsonAsync<List<AnalyticsReport>>("api/Report/Status-Analytics")
               ?? new List<AnalyticsReport>();
    }
    public async Task<FluctuationReport> GetFluctuationReportAsync(DateTime? fromDate, DateTime? toDate)
    {
        string from = fromDate?.ToString("yyyy-MM-ddTHH:mm:ss") ?? "";
        string to = toDate?.ToString("yyyy-MM-ddTHH:mm:ss") ?? "";

        var url = $"api/Report/Fluctuation?from={from}&to={to}";

        return await _httpClient.GetFromJsonAsync<FluctuationReport>(url)
               ?? new FluctuationReport();
    }
}
