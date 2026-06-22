# Telerik UI Generator Loan Demo

A Blazor Web App demo showcasing Telerik UI for Blazor components with a loan management dashboard and AI chat integration.

## Prerequisites

- [.NET 10 SDK](https://dotnet.microsoft.com/download)
- A valid [Telerik UI for Blazor](https://www.telerik.com/blazor-ui) license

## Configuration

Before running the app, set the Chat API password in `appsettings.json` (or use user secrets):

```json
"ChatApi": {
  "BaseUrl": "https://app-bcjtoivmhkvue.azurewebsites.net/",
  "Username": "demo",
  "Password": "<your password here>"
}
```

Using .NET user secrets (recommended):

```bash
dotnet user-secrets set "ChatApi:Password" "<your password>"
```

## Running the App

```bash
dotnet run
```

Then open `https://localhost:5001` (or the URL shown in the terminal) in your browser.

## Project Structure

| Path | Description |
|------|-------------|
| `Components/Pages/` | Blazor page components (Home, etc.) |
| `Components/Layout/` | App shell and layout components |
| `Models/` | Data models for loans and chat |
| `Services/` | `LoanDataService` and `ChatService` implementations |
| `wwwroot/` | Static assets and CSS themes |
