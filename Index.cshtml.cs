using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Authentication;
using Microsoft.AspNetCore.Mvc;
using Microsoft.AspNetCore.Mvc.RazorPages;
using Microsoft.Data.Sqlite;
using System.Security.Claims;

namespace SecureNotes
{
    [Authorize]
    public class NotesModel : PageModel
    {
        [BindProperty]
        public string strNote { get; set; } = "";
        public List<string> strNotes { get; set; } = new List<string>();
        public string strError { get; set; } = "";

        public void OnGet()
        {
            LoadNotes();
        }
        //------------------------------------------------------------------------
        public IActionResult OnPost()
        {
            //Validation
            if (!ModelState.IsValid || string.IsNullOrWhiteSpace(strNote) || strNote.Length > 250)
            {
                strError = "Please enter a note between 1-250 characters!";
                LoadNotes();
                return Page();
            }

            long iUserID = GetUserID();
            using (SqliteConnection connection = Database.Open())
            {
                using (SqliteCommand command = connection.CreateCommand())
                {
                    //Save note using parameters
                    command.CommandText = "INSERT INTO Notes (UserId, Body) VALUES ($user, $body)";
                    command.Parameters.AddWithValue("$user", iUserID);
                    command.Parameters.AddWithValue("$body", strNote);
                    command.ExecuteNonQuery();
                }
            }
            return RedirectToPage("/Index");
        }
        //------------------------------------------------------------------------
        private long GetUserID()
        {
            //Read ID from authenticated cookie, not from user input
            string strUserID = User.FindFirstValue(ClaimTypes.NameIdentifier) ?? "";
            long iUserID = Convert.ToInt64(strUserID);
            return iUserID;
        }
        //------------------------------------------------------------------------
        private void LoadNotes()
        {
            long iUserID = GetUserID();
            using (SqliteConnection connection = Database.Open())
            {
                using (SqliteCommand command = connection.CreateCommand())
                {
                    //Only display notes belonging to current user
                    command.CommandText = "SELECT Body FROM Notes WHERE UserId = $user ORDER BY Id DESC";
                    command.Parameters.AddWithValue("$user", iUserID);
                    using (SqliteDataReader reader = command.ExecuteReader())
                    {
                        while (reader.Read())
                        {
                            strNotes.Add(reader.GetString(0));
                        }
                    }
                }
            }
        }
        //------------------------------------------------------------------------
        public async Task<IActionResult> OnPostLogoutAsync()
        {
            await HttpContext.SignOutAsync();
            return RedirectToPage("/Login");
        }
    }
}
