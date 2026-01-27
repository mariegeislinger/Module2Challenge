using Microsoft.AspNetCore.Mvc;
using Microsoft.AspNetCore.Mvc.RazorPages;

namespace Module2Challenge.Pages;

public class IndexModel : PageModel
{
    [BindProperty]
    public double Miles { get; set; }

    [BindProperty]
    public double Gallons { get; set; }

    public double MPG { get; set; }
    public bool ShowResult { get; set; }

    public void OnGet()
    {
        ShowResult = false;
    }

    public void OnPost()
    {
        if (Gallons > 0)
        {
            MPG = Miles / Gallons;
            ShowResult = true;
        }
    }
}
