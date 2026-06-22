namespace BlazorWebApp.Models;

public enum LoanPurpose
{
    HomePurchase,
    Refinance,
    BusinessExpansion,
    Education,
    PersonalCredit
}

public enum ApplicationStatus
{
    Pending,
    Approved,
    Denied,
    UnderReview
}

public enum RiskTier
{
    Low,
    Medium,
    High
}

public class LoanApplicant
{
    public Guid Id { get; set; }
    public string AccountId { get; set; } = string.Empty;
    public string FullName { get; set; } = string.Empty;
    public decimal LoanAmount { get; set; }
    public int CreditScore { get; set; }
    public decimal AnnualIncome { get; set; }
    public double EmploymentYears { get; set; }
    public double DebtToIncomeRatio { get; set; }
    public LoanPurpose LoanPurpose { get; set; }
    public ApplicationStatus Status { get; set; }
    public DateTime ApplicationDate { get; set; }
    public RiskTier RiskTier { get; set; }
}

public class DashboardStats
{
    public int TotalApplications { get; set; }
    public decimal TotalLoanVolume { get; set; }
    public double ApprovalRate { get; set; }
    public double DenialRate { get; set; }
    public double AvgCreditScore { get; set; }
    public int PendingReviews { get; set; }
}

public class ChartDataPoint
{
    public string Category { get; set; } = string.Empty;
    public double Value { get; set; }
    public string Series { get; set; } = string.Empty;
}

public class EligibilityResult
{
    public Guid ApplicantId { get; set; }
    public string ApplicantName { get; set; } = string.Empty;
    public bool IsEligible { get; set; }
    public int Score { get; set; }
    public List<string> Reasons { get; set; } = [];
    public List<string> Recommendations { get; set; } = [];
    public RiskTier RiskTier { get; set; }
    public decimal MaxApprovedAmount { get; set; }
    public DateTime EvaluatedAt { get; set; }
}
