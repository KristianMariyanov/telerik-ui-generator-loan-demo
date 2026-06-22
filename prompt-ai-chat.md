#telerik_component_assistant

Add a new **Loan Eligibility Review** component to the existing `Home.razor` page. Place it beside smart grid, in the current placeholder that contains AI assisted sidebar. 
Do not add or remove other sections and do not touch any existing sections that are not needed for the addition.

---

## Layout

Extend the existing section that contains smart loan grid and AI chat placeholder section

- **Left panel** — Add functionality to the existing grid to select a row. When row is selected additional button should appear for "Check Eligibility", enabled only when one row is selected.
- **Right panel** — `TelerikChat` sidebar acting as the eligibility agent. To add this component, you will need to change the existing placeholder section in the AI sidebar. Matches the dark glassmorphism style of the existing sidebar.

The layout collapses to single column on mobile.

---

## Behaviour

- Clicking **Check Eligibility** appends a user message to the chat summarising the selected applicant (name, credit score, DTI, loan amount), then calls `IChatService.SendEligibilityQueryAsync`.
- While the call is in-flight, show the `TelerikChat` typing indicator.
- The agent reply formats the `EligibilityResult`: verdict (eligible / not eligible), score, risk tier, max approved amount, findings, and recommendations.
- If no applicant is selected and the user types freely, the agent prompts them to select one first.
- Seed the chat with a greeting: *"Select a loan applicant from the grid and press Check Eligibility, or type a question."*

---

## Code guidance

- Inject `ILoanDataService`  (already registered in DI).
- Load applicants and seed the greeting inside the existing `OnInitializedAsync` — do not add a new override.
- Keep chat state (`List<ChatMessage>`, `ChatUser` for user and agent, `bool` typing flag) as private fields.

---

## Constraints

- Do **not** touch existing markup, CSS, or `@code` members.
- Do **not** add features beyond what is described.
- Do not add additional grid or AI section. These should be already available and we need just to extend them.
- Before finishing, ensure the project can build and validator tool passes. Do not stop until these two are completed

