#telerik_ui_generator 

Build a responsive, production-quality fintech loan operations dashboard

This should be a **single-screen dashboard**, not a multi-page application and not a generic component showcase. The experience should feel like a modern AI-powered SaaS product with a polished dark-mode interface, strong visual hierarchy, and clean responsive behavior.

---

## Core Goal

Create a working demo that highlights only three key experiences:

- KPI cards across the top for high-level loan portfolio metrics  

- A Smart Grid as the main hero section for loan application review  

- A persistent AI assistant sidebar placeholder that explains applicant risk patterns and supports simple actions  
- Use ready data in #LoanDataSeeder
- Do not include any additional components.


---

## Design Direction

- Dark mode only  
- Modern fintech SaaS aesthetic  
- Deep navy / near-black background  
- Emerald accent #00C896  
- Glassmorphism-style cards with subtle blur and soft borders  
- Clean spacing, polished hover states, and premium visual depth  
- Responsive layout that works well on desktop, tablet, and mobile  

---

## Layout

### Top Bar

Include:

- logo

- Subline: *Real-time loan application intelligence*  

- Small "Powered by Telerik Blazor" badge  

- AI search input with placeholder: **Ask AI anything…**  

- Notification icon  

- User avatar  

Keep this bar minimal and polished.

---

## Section 1: KPI Cards

Add 4 to 6 KPI cards in a responsive row. Use the `DashboardStats` model fields.

### Suggested Metrics

- Total Applications (`TotalApplications`)  

- Total Loan Volume (`TotalLoanVolume`)  

- Approval Rate (`ApprovalRate`)  

- Denial Rate (`DenialRate`)  

- Avg. Credit Score (`AvgCreditScore`)  

- Pending Reviews (`PendingReviews`)  

### Each Card Should Include

- Metric label  

- Large value  

- Delta badge  

- Small sparkline or progress accent  

These cards should feel elegant and readable, not crowded.

---

## Section 2: Smart Grid (Hero Component)

Use **Telerik Blazor Grid** as the centerpiece of the page. Bind it to a list of `LoanApplicant` records.

### Include

- A natural language filter input above the grid with placeholder: **Filter with AI…**  

- 2 or 3 quick filter chips such as:  

  - Pending review  

  - High risk  

  - High value  

### Grid Columns

- Account ID (`AccountId`)  

- Full Name (`FullName`)  

- Loan Amount (`LoanAmount`)  

- Loan Purpose (`LoanPurpose`)  

- Credit Score (`CreditScore`)  

- Debt-to-Income Ratio (`DebtToIncomeRatio`)  

- Risk Tier (`RiskTier`)  

- Status (`Status`)  

- Application Date (`ApplicationDate`)  

### Requirements

- Modern dark styling  

- Row hover states  

- Strong visual hierarchy  

- Status badges for `ApplicationStatus` (Pending, Approved, Denied, UnderReview)  

- Risk tier displayed as a color-coded badge (Low = green, Medium = amber, High = red)  

- Credit score rendered as a visual bar or progress indicator  

- Responsive behavior for smaller screens  

The grid should feel like a real loan operations command center, not a plain table.

---

## Section 3: AI Assistant Sidebar

Add a persistent right-side AI panel on desktop.  

On tablet/mobile, it should collapse or move below the main content.

Do not include anything there for now. Just leave it as a placeholder for next iteration

---

## Data Context
Use #file:LoanModels.cs to see the schema. Use data from #LoanDataSeeder

---
#Rules
- Continue until the page is ready, the app can be build and the validator tool succeeds
- Prioritize responsiveness and maintainability over adding more features