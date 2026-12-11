# Secure Programming Assignment 2
Local classroom demo only. Requires .NET 8 SDK and NuGet access.

Run from this folder:

    dotnet dev-certs https --trust
    dotnet restore
    dotnet run

Open https://localhost:7180. Alternatively open SecureNotes.csproj in Visual Studio 2022 with ASP.NET and web development installed, and run the SecureNotes profile.

Demo accounts: student / DemoPass123! and tester / TestPass123!
The database notes.db is created automatically. Stop the app and delete notes.db to reset it.

## Presentation (15 minutes)
- 0–2: Log in, save a normal note, refresh.
- 2–5: Enter `' OR '1'='1' --` as username, any password. Login fails. Show parameter binding in Login.cshtml.cs. Save `It's a test` as a note to show apostrophes work.
- 5–7: Save `<script>alert('XSS')</script>` as a note. It appears as text. Show @note in Index.cshtml and inspect escaped HTML in browser dev tools.
- 7–9: Open notes.db using a SQLite viewer and show PasswordHash, not plaintext. Explain PasswordHasher and random salts in Database.cs.
- 9–11: Log out and visit /. Log in as tester and show student notes are absent. Show [Authorize] and UserId filtering.
- 11–13: Remove maxlength from textarea using browser developer tools and submit 251 characters. Server rejects it. Show OnPost validation.
- 13–15: Inspect hidden __RequestVerificationToken in form. Remove it using developer tools and submit a normal note; expect HTTP 400. Show HttpOnly, Secure and SameSite settings in Program.cs and browser cookie inspector.

## Limitations
Known demo passwords in source, no registration, no rate limiting or account lockout, no production logging or deployment configuration. Only run locally with dummy data. This is an educational example, not a production-ready service. Source reviewed but not executed in the generation environment (no .NET SDK installed).
