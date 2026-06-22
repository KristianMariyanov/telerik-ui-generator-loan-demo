using BlazorWebApp.Models;

namespace BlazorWebApp.Services;

public interface ILoanDataService
{
    Task<IEnumerable<LoanApplicant>> GetApplicantsAsync();
    Task<LoanApplicant?> GetApplicantByIdAsync(Guid id);
    Task<DashboardStats> GetDashboardStatsAsync();
    Task<IEnumerable<ChartDataPoint>> GetApplicationsByPurposeAsync();
    Task<IEnumerable<ChartDataPoint>> GetApplicationsByStatusAsync();
    Task<IEnumerable<ChartDataPoint>> GetMonthlyVolumeAsync();
}
