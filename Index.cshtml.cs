using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Authentication;
using Microsoft.AspNetCore.Mvc;
using Microsoft.AspNetCore.Mvc.RazorPages;
using System.Security.Claims;

[Authorize]
public class NotesModel : PageModel
{
    [BindProperty] public string Note { get; set; } = "";
    public List<string> Notes { get; set; } = new();
    public string Error { get; set; } = "";
    private long UserId => long.Parse(User.FindFirstValue(ClaimTypes.NameIdentifier)!);

    public void OnGet() => LoadNotes();

    public IActionResult OnPost()
    {
        // Validate on the server, not just in the browser.
        if (!ModelState.IsValid || string.IsNullOrWhiteSpace(Note) || Note.Length > 250)
        {
            Error = "Enter a note between 1 and 250 characters.";
            LoadNotes();
            return Page();
        }
        using var connection = Database.Open();
        using var command = connection.CreateCommand();
        command.CommandText = "INSERT INTO Notes (UserId, Body) VALUES ($user, $body)";
        command.Parameters.AddWithValue("$user", UserId);
        command.Parameters.AddWithValue("$body", Note);
        command.ExecuteNonQuery();
        return RedirectToPage("/Index");
    }

    private void LoadNotes()
    {
        using var connection = Database.Open();
        using var command = connection.CreateCommand();
        // Only load notes belonging to the authenticated user.
        command.CommandText = "SELECT Body FROM Notes WHERE UserId = $user ORDER BY Id DESC";
        command.Parameters.AddWithValue("$user", UserId);
        using var reader = command.ExecuteReader();
        while (reader.Read()) Notes.Add(reader.GetString(0));
    }

    public async Task<IActionResult> OnPostLogoutAsync()
    {
        await HttpContext.SignOutAsync();
        return RedirectToPage("/Login");
    }
}
