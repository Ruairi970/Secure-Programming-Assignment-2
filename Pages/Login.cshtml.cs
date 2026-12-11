using Microsoft.AspNetCore.Mvc;
using Microsoft.AspNetCore.Mvc.RazorPages;
using Microsoft.AspNetCore.Authentication;
using Microsoft.AspNetCore.Authentication.Cookies;
using Microsoft.AspNetCore.Identity;
using Microsoft.Data.Sqlite;
using System.Security.Claims;

namespace SecureNotes
{
    public class LoginModel : PageModel
    {
        [BindProperty]
        public string strUsername { get; set; } = "";
        [BindProperty]
        public string strPassword { get; set; } = "";
        public string strError { get; set; } = "";

        public async Task<IActionResult> OnPostAsync()
        {
            //Validation
            if (!ModelState.IsValid || string.IsNullOrWhiteSpace(strUsername) || strUsername.Length > 50 || string.IsNullOrEmpty(strPassword) || strPassword.Length > 128)
            {
                strError = "Invalid username or password!";
                return Page();
            }

            long iUserID = 0;
            string strHash = "";
            bool bFound = false;

            using (SqliteConnection connection = Database.Open())
            {
                using (SqliteCommand command = connection.CreateCommand())
                {
                    //SQL injection prevention
                    command.CommandText = "SELECT Id, PasswordHash FROM Users WHERE Username = $name";
                    command.Parameters.AddWithValue("$name", strUsername);

                    using (SqliteDataReader reader = command.ExecuteReader())
                    {
                        if (reader.Read())
                        {
                            iUserID = reader.GetInt64(0);
                            strHash = reader.GetString(1);
                            bFound = true;
                        }
                    }
                }
            }

            //Check password
            if (bFound == true)
            {
                PasswordHasher<string> hasher = new PasswordHasher<string>();
                PasswordVerificationResult result = hasher.VerifyHashedPassword(strUsername, strHash, strPassword);

                if (result != PasswordVerificationResult.Failed)
                {
                    await LoginUser(iUserID);
                    return RedirectToPage("/Index");
                }
            }
            strError = "Invalid username or password!";
            return Page();
        }
        //------------------------------------------------------------------------
        private async Task LoginUser(long iUserID)
        {
            //Store authenticated user details in cookie
            Claim[] claims = new Claim[2];
            claims[0] = new Claim(ClaimTypes.NameIdentifier, iUserID.ToString());
            claims[1] = new Claim(ClaimTypes.Name, strUsername);

            ClaimsIdentity identity = new ClaimsIdentity(claims, CookieAuthenticationDefaults.AuthenticationScheme);
            ClaimsPrincipal user = new ClaimsPrincipal(identity);
            await HttpContext.SignInAsync(user);
        }
    }
}
