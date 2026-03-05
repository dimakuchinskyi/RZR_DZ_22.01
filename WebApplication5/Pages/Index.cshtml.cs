using Microsoft.AspNetCore.Mvc;
using Microsoft.AspNetCore.Mvc.RazorPages;
using WebApplication5.Models;

namespace WebApplication5.Pages;

public class IndexModel : PageModel
{
    [BindProperty]
    public EventRegistration? NewRegistration { get; set; }
    
    public List<EventRegistration> Registrations { get; } = new();
    
    public bool ShowTable { get; private set; }

    public void OnGet()
    {
    }

    public IActionResult OnPost()
    {
        if (!ModelState.IsValid || NewRegistration == null)
        {
            ShowTable = false;
            return Page();
        }

        NewRegistration.RegisteredAt = DateTime.Now;
        Registrations.Add(NewRegistration);
        ShowTable = true;
        
        return Page();
    }
}