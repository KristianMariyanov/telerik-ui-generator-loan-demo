using System.Net.Http.Headers;
using System.Text;
using System.Text.Json;
using BlazorWebApp.Models;

namespace BlazorWebApp.Services;

public class ChatService : IChatService
{
    private const string EligibilitySystemContext = """
        You are a loan eligibility AI assistant for a large financial institution.
        You have access to the applicant's profile and a structured eligibility evaluation.
        Provide clear, professional, and concise analysis. Highlight key risk factors,
        support your conclusions with the data provided, and suggest actionable next steps.
        Do not fabricate data beyond what is given.
        """;

    private readonly HttpClient _httpClient;
    private static readonly JsonSerializerOptions _jsonOptions = new(JsonSerializerDefaults.Web);

    public ChatService(HttpClient httpClient)
    {
        _httpClient = httpClient;
    }

    public async Task<ChatResponse> SendMessageAsync(string message, string? sessionId)
    {
        var body = JsonSerializer.Serialize(new ChatRequest
        {
            Message = message,
            SessionId = sessionId
        }, _jsonOptions);

        using var request = new HttpRequestMessage(HttpMethod.Post, "api/chat")
        {
            Content = new StringContent(body, Encoding.UTF8, "application/json")
        };

        var response = await _httpClient.SendAsync(request);
        response.EnsureSuccessStatusCode();

        var payload = await response.Content.ReadFromJsonAsync<ChatResponse>(_jsonOptions)
            ?? throw new InvalidOperationException("Empty response from chat service.");

        return payload;
    }

    public Task<ChatResponse> SendEligibilityQueryAsync(
        string message,
        LoanApplicant applicant,
        EligibilityResult result,
        string? sessionId)
    {
        var enrichedMessage = $"""
            {EligibilitySystemContext}

            === Applicant Profile ===
            Name:                {applicant.FullName}
            Account ID:          {applicant.AccountId}
            Loan Purpose:        {applicant.LoanPurpose}
            Requested Amount:    {applicant.LoanAmount:C0}
            Annual Income:       {applicant.AnnualIncome:C0}
            Credit Score:        {applicant.CreditScore}
            Debt-to-Income:      {applicant.DebtToIncomeRatio:F1}%
            Employment Years:    {applicant.EmploymentYears:F1}
            Application Date:    {applicant.ApplicationDate:d}

            === Eligibility Evaluation ===
            Eligible:            {(result.IsEligible ? "YES" : "NO")}
            Score:               {result.Score}/100
            Risk Tier:           {result.RiskTier}
            Max Approved Amount: {(result.IsEligible ? result.MaxApprovedAmount.ToString("C0") : "N/A")}

            Findings:
            {string.Join("\n", result.Reasons.Select(r => $"  - {r}"))}

            Recommendations:
            {(result.Recommendations.Any() ? string.Join("\n", result.Recommendations.Select(r => $"  - {r}")) : "  None")}

            === User Question ===
            {message}
            """;

        return SendMessageAsync(enrichedMessage, sessionId);
    }

    public Task<ChatResponse> SendApplicantQueryAsync(
        string message,
        LoanApplicant applicant,
        string? sessionId)
    {
        var enrichedMessage = $"""
            {EligibilitySystemContext}

            === Applicant Profile ===
            Name:                {applicant.FullName}
            Account ID:          {applicant.AccountId}
            Loan Purpose:        {applicant.LoanPurpose}
            Requested Amount:    {applicant.LoanAmount:C0}
            Annual Income:       {applicant.AnnualIncome:C0}
            Credit Score:        {applicant.CreditScore}
            Debt-to-Income:      {applicant.DebtToIncomeRatio:F1}%
            Employment Years:    {applicant.EmploymentYears:F1}
            Application Date:    {applicant.ApplicationDate:d}

            === User Question ===
            {message}
            """;

        return SendMessageAsync(enrichedMessage, sessionId);
    }
}
