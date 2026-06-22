using BlazorWebApp.Models;

namespace BlazorWebApp.Services;

public class LoanDataService : ILoanDataService
{
    private static readonly List<LoanApplicant> _applicants = SeedApplicants();

    public Task<IEnumerable<LoanApplicant>> GetApplicantsAsync()
        => Task.FromResult<IEnumerable<LoanApplicant>>(_applicants);

    public Task<LoanApplicant?> GetApplicantByIdAsync(Guid id)
        => Task.FromResult(_applicants.FirstOrDefault(a => a.Id == id));

    public Task<DashboardStats> GetDashboardStatsAsync()
    {
        int total = _applicants.Count;
        int approved = _applicants.Count(a => a.Status == ApplicationStatus.Approved);
        int denied = _applicants.Count(a => a.Status == ApplicationStatus.Denied);
        int pending = _applicants.Count(a =>
            a.Status == ApplicationStatus.Pending || a.Status == ApplicationStatus.UnderReview);

        var stats = new DashboardStats
        {
            TotalApplications = total,
            TotalLoanVolume = _applicants.Sum(a => a.LoanAmount),
            ApprovalRate = Math.Round((double)approved / total * 100, 1),
            DenialRate = Math.Round((double)denied / total * 100, 1),
            AvgCreditScore = Math.Round(_applicants.Average(a => a.CreditScore), 0),
            PendingReviews = pending
        };

        return Task.FromResult(stats);
    }

    public Task<IEnumerable<ChartDataPoint>> GetApplicationsByPurposeAsync()
    {
        var data = _applicants
            .GroupBy(a => a.LoanPurpose)
            .Select(g => new ChartDataPoint
            {
                Category = g.Key.ToString(),
                Value = g.Count(),
                Series = "Applications"
            });
        return Task.FromResult(data);
    }

    public Task<IEnumerable<ChartDataPoint>> GetApplicationsByStatusAsync()
    {
        var data = _applicants
            .GroupBy(a => a.Status)
            .Select(g => new ChartDataPoint
            {
                Category = g.Key.ToString(),
                Value = g.Count(),
                Series = "Status"
            });
        return Task.FromResult(data);
    }

    public Task<IEnumerable<ChartDataPoint>> GetMonthlyVolumeAsync()
    {
        var data = _applicants
            .GroupBy(a => a.ApplicationDate.ToString("MMM yyyy"))
            .OrderBy(g => DateTime.ParseExact(g.Key, "MMM yyyy", null))
            .Select(g => new ChartDataPoint
            {
                Category = g.Key,
                Value = (double)g.Sum(a => a.LoanAmount),
                Series = "Loan Volume"
            });
        return Task.FromResult(data);
    }

    private static List<LoanApplicant> SeedApplicants()
    {
        var baseDate = new DateTime(2026, 1, 1);

        return
        [
            // Approved — strong profiles
            new LoanApplicant
            {
                Id = new Guid("a1000000-0000-0000-0000-000000000001"),
                AccountId = "BNK-10421",
                FullName = "Margaret Collins",
                LoanAmount = 320_000,
                CreditScore = 768,
                AnnualIncome = 115_000,
                EmploymentYears = 9.5,
                DebtToIncomeRatio = 21.4,
                LoanPurpose = LoanPurpose.HomePurchase,
                Status = ApplicationStatus.Approved,
                ApplicationDate = baseDate.AddDays(3),
                RiskTier = RiskTier.Low
            },
            new LoanApplicant
            {
                Id = new Guid("a1000000-0000-0000-0000-000000000002"),
                AccountId = "BNK-10537",
                FullName = "James Thornton",
                LoanAmount = 180_000,
                CreditScore = 741,
                AnnualIncome = 92_000,
                EmploymentYears = 6.0,
                DebtToIncomeRatio = 28.7,
                LoanPurpose = LoanPurpose.Refinance,
                Status = ApplicationStatus.Approved,
                ApplicationDate = baseDate.AddDays(7),
                RiskTier = RiskTier.Low
            },
            new LoanApplicant
            {
                Id = new Guid("a1000000-0000-0000-0000-000000000003"),
                AccountId = "BNK-10612",
                FullName = "Sophia Bennett",
                LoanAmount = 250_000,
                CreditScore = 755,
                AnnualIncome = 130_000,
                EmploymentYears = 11.0,
                DebtToIncomeRatio = 19.2,
                LoanPurpose = LoanPurpose.BusinessExpansion,
                Status = ApplicationStatus.Approved,
                ApplicationDate = baseDate.AddDays(12),
                RiskTier = RiskTier.Low
            },
            new LoanApplicant
            {
                Id = new Guid("a1000000-0000-0000-0000-000000000004"),
                AccountId = "BNK-10784",
                FullName = "Daniel Hartley",
                LoanAmount = 95_000,
                CreditScore = 729,
                AnnualIncome = 78_000,
                EmploymentYears = 4.5,
                DebtToIncomeRatio = 30.1,
                LoanPurpose = LoanPurpose.Education,
                Status = ApplicationStatus.Approved,
                ApplicationDate = baseDate.AddDays(15),
                RiskTier = RiskTier.Low
            },
            new LoanApplicant
            {
                Id = new Guid("a1000000-0000-0000-0000-000000000005"),
                AccountId = "BNK-10853",
                FullName = "Claire Whitfield",
                LoanAmount = 420_000,
                CreditScore = 782,
                AnnualIncome = 160_000,
                EmploymentYears = 14.0,
                DebtToIncomeRatio = 18.6,
                LoanPurpose = LoanPurpose.HomePurchase,
                Status = ApplicationStatus.Approved,
                ApplicationDate = baseDate.AddDays(20),
                RiskTier = RiskTier.Low
            },
            new LoanApplicant
            {
                Id = new Guid("a1000000-0000-0000-0000-000000000006"),
                AccountId = "BNK-10902",
                FullName = "Robert Ashford",
                LoanAmount = 150_000,
                CreditScore = 718,
                AnnualIncome = 85_000,
                EmploymentYears = 5.5,
                DebtToIncomeRatio = 33.5,
                LoanPurpose = LoanPurpose.PersonalCredit,
                Status = ApplicationStatus.Approved,
                ApplicationDate = baseDate.AddDays(25),
                RiskTier = RiskTier.Medium
            },
            new LoanApplicant
            {
                Id = new Guid("a1000000-0000-0000-0000-000000000007"),
                AccountId = "BNK-11074",
                FullName = "Helena Morrison",
                LoanAmount = 560_000,
                CreditScore = 794,
                AnnualIncome = 210_000,
                EmploymentYears = 18.0,
                DebtToIncomeRatio = 15.3,
                LoanPurpose = LoanPurpose.BusinessExpansion,
                Status = ApplicationStatus.Approved,
                ApplicationDate = baseDate.AddDays(32),
                RiskTier = RiskTier.Low
            },
            new LoanApplicant
            {
                Id = new Guid("a1000000-0000-0000-0000-000000000008"),
                AccountId = "BNK-11189",
                FullName = "Thomas Gallagher",
                LoanAmount = 210_000,
                CreditScore = 736,
                AnnualIncome = 98_000,
                EmploymentYears = 7.0,
                DebtToIncomeRatio = 26.8,
                LoanPurpose = LoanPurpose.Refinance,
                Status = ApplicationStatus.Approved,
                ApplicationDate = baseDate.AddDays(38),
                RiskTier = RiskTier.Low
            },

            // Pending — borderline
            new LoanApplicant
            {
                Id = new Guid("a1000000-0000-0000-0000-000000000009"),
                AccountId = "BNK-11245",
                FullName = "Olivia Chambers",
                LoanAmount = 175_000,
                CreditScore = 672,
                AnnualIncome = 64_000,
                EmploymentYears = 2.5,
                DebtToIncomeRatio = 38.9,
                LoanPurpose = LoanPurpose.HomePurchase,
                Status = ApplicationStatus.Pending,
                ApplicationDate = baseDate.AddDays(44),
                RiskTier = RiskTier.Medium
            },
            new LoanApplicant
            {
                Id = new Guid("a1000000-0000-0000-0000-000000000010"),
                AccountId = "BNK-11310",
                FullName = "Kevin Sandoval",
                LoanAmount = 80_000,
                CreditScore = 688,
                AnnualIncome = 55_000,
                EmploymentYears = 3.0,
                DebtToIncomeRatio = 40.2,
                LoanPurpose = LoanPurpose.Education,
                Status = ApplicationStatus.Pending,
                ApplicationDate = baseDate.AddDays(50),
                RiskTier = RiskTier.Medium
            },
            new LoanApplicant
            {
                Id = new Guid("a1000000-0000-0000-0000-000000000011"),
                AccountId = "BNK-11402",
                FullName = "Priya Nair",
                LoanAmount = 290_000,
                CreditScore = 695,
                AnnualIncome = 88_000,
                EmploymentYears = 3.5,
                DebtToIncomeRatio = 36.5,
                LoanPurpose = LoanPurpose.HomePurchase,
                Status = ApplicationStatus.Pending,
                ApplicationDate = baseDate.AddDays(57),
                RiskTier = RiskTier.Medium
            },
            new LoanApplicant
            {
                Id = new Guid("a1000000-0000-0000-0000-000000000012"),
                AccountId = "BNK-11488",
                FullName = "Aaron Fitzgerald",
                LoanAmount = 120_000,
                CreditScore = 703,
                AnnualIncome = 71_000,
                EmploymentYears = 2.0,
                DebtToIncomeRatio = 35.8,
                LoanPurpose = LoanPurpose.PersonalCredit,
                Status = ApplicationStatus.Pending,
                ApplicationDate = baseDate.AddDays(62),
                RiskTier = RiskTier.Medium
            },
            new LoanApplicant
            {
                Id = new Guid("a1000000-0000-0000-0000-000000000013"),
                AccountId = "BNK-11553",
                FullName = "Natalie Cruz",
                LoanAmount = 340_000,
                CreditScore = 711,
                AnnualIncome = 102_000,
                EmploymentYears = 4.0,
                DebtToIncomeRatio = 34.1,
                LoanPurpose = LoanPurpose.Refinance,
                Status = ApplicationStatus.Pending,
                ApplicationDate = baseDate.AddDays(68),
                RiskTier = RiskTier.Medium
            },

            // Under Review — mixed
            new LoanApplicant
            {
                Id = new Guid("a1000000-0000-0000-0000-000000000014"),
                AccountId = "BNK-11620",
                FullName = "Ethan Bradley",
                LoanAmount = 480_000,
                CreditScore = 680,
                AnnualIncome = 135_000,
                EmploymentYears = 1.5,
                DebtToIncomeRatio = 42.3,
                LoanPurpose = LoanPurpose.BusinessExpansion,
                Status = ApplicationStatus.UnderReview,
                ApplicationDate = baseDate.AddDays(74),
                RiskTier = RiskTier.High
            },
            new LoanApplicant
            {
                Id = new Guid("a1000000-0000-0000-0000-000000000015"),
                AccountId = "BNK-11705",
                FullName = "Laura Jennings",
                LoanAmount = 220_000,
                CreditScore = 665,
                AnnualIncome = 75_000,
                EmploymentYears = 2.0,
                DebtToIncomeRatio = 41.7,
                LoanPurpose = LoanPurpose.HomePurchase,
                Status = ApplicationStatus.UnderReview,
                ApplicationDate = baseDate.AddDays(80),
                RiskTier = RiskTier.High
            },
            new LoanApplicant
            {
                Id = new Guid("a1000000-0000-0000-0000-000000000016"),
                AccountId = "BNK-11789",
                FullName = "Marcus Webb",
                LoanAmount = 135_000,
                CreditScore = 715,
                AnnualIncome = 68_000,
                EmploymentYears = 5.0,
                DebtToIncomeRatio = 43.9,
                LoanPurpose = LoanPurpose.PersonalCredit,
                Status = ApplicationStatus.UnderReview,
                ApplicationDate = baseDate.AddDays(85),
                RiskTier = RiskTier.High
            },
            new LoanApplicant
            {
                Id = new Guid("a1000000-0000-0000-0000-000000000017"),
                AccountId = "BNK-11844",
                FullName = "Isabelle Fontaine",
                LoanAmount = 390_000,
                CreditScore = 698,
                AnnualIncome = 118_000,
                EmploymentYears = 3.0,
                DebtToIncomeRatio = 39.4,
                LoanPurpose = LoanPurpose.BusinessExpansion,
                Status = ApplicationStatus.UnderReview,
                ApplicationDate = baseDate.AddDays(90),
                RiskTier = RiskTier.Medium
            },

            // Denied — poor profiles
            new LoanApplicant
            {
                Id = new Guid("a1000000-0000-0000-0000-000000000018"),
                AccountId = "BNK-11920",
                FullName = "Derek Howell",
                LoanAmount = 160_000,
                CreditScore = 598,
                AnnualIncome = 42_000,
                EmploymentYears = 0.5,
                DebtToIncomeRatio = 57.3,
                LoanPurpose = LoanPurpose.HomePurchase,
                Status = ApplicationStatus.Denied,
                ApplicationDate = baseDate.AddDays(96),
                RiskTier = RiskTier.High
            },
            new LoanApplicant
            {
                Id = new Guid("a1000000-0000-0000-0000-000000000019"),
                AccountId = "BNK-12001",
                FullName = "Tanya Reeves",
                LoanAmount = 95_000,
                CreditScore = 612,
                AnnualIncome = 38_000,
                EmploymentYears = 1.0,
                DebtToIncomeRatio = 51.8,
                LoanPurpose = LoanPurpose.PersonalCredit,
                Status = ApplicationStatus.Denied,
                ApplicationDate = baseDate.AddDays(102),
                RiskTier = RiskTier.High
            },
            new LoanApplicant
            {
                Id = new Guid("a1000000-0000-0000-0000-000000000020"),
                AccountId = "BNK-12087",
                FullName = "Victor Osei",
                LoanAmount = 275_000,
                CreditScore = 631,
                AnnualIncome = 55_000,
                EmploymentYears = 1.5,
                DebtToIncomeRatio = 48.6,
                LoanPurpose = LoanPurpose.BusinessExpansion,
                Status = ApplicationStatus.Denied,
                ApplicationDate = baseDate.AddDays(108),
                RiskTier = RiskTier.High
            }
        ];
    }
}
