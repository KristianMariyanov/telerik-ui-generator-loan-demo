using BlazorWebApp.Models;

namespace BlazorWebApp.Services;

public interface IChatService
{
    Task<ChatResponse> SendMessageAsync(string message, string? sessionId);
    Task<ChatResponse> SendEligibilityQueryAsync(string message, LoanApplicant applicant, EligibilityResult result, string? sessionId);
    Task<ChatResponse> SendApplicantQueryAsync(string message, LoanApplicant applicant, string? sessionId);
}
