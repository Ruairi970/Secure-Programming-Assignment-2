using Microsoft.AspNetCore.Mvc;
using Microsoft.AspNetCore.Mvc.RazorPages;
using Microsoft.AspNetCore.Authentication;
using Microsoft.AspNetCore.Authentication.Cookies;
using Microsoft.AspNetCore.Identity;
using System.Security.Claims;

public class LoginModel : PageModel
{
    [BindProperty] public string Username { get; set; } = "";
    [BindProperty] public string Password { get; set; } = "";
    public string Error { get; set; } = "";

    public async Task<IActionResult> OnPostAsync()
    {
        if (!ModelState.IsValid || string.IsNullOrWhiteSpace(Username) ||
            Username.Length > 50 || string.IsNullOrEmpty(Password) || Password.Length > 128)
        {
            Error = "Invalid username or password.";
            return Page();
        }

        using var connection = Database.Open();
        using var command = connection.CreateCommand();
        // Parameters keep user input separate from SQL instructions.
        command.CommandText = "SELECT Id, PasswordHash FROM Users WHERE Username = $name";
        command.Parameters.AddWithValue("$name", Username);
        using var reader = command.ExecuteReader();
        if (reader.Read())
        {
            var hasher = new PasswordHasher<string>();
            var result = hasher.VerifyHashedPassword(Username, reader.GetString(1), Password);
            if (result != PasswordVerificationResult.Failed)
            {
                var claims = new[] {
                    new Claim(ClaimTypes.NameIdentifier, reader.GetInt64(0).ToString()),
                    new Claim(ClaimTypes.Name, Username)
                };
                var identity = new ClaimsIdentity(claims, CookieAuthenticationDefaults.AuthenticationScheme);
                await HttpContext.SignInAsync(new ClaimsPrincipal(identity));
                return RedirectToPage("/Index");
            }
        }
        Error = "Invalid username or password.";
        return Page();
    }
}
