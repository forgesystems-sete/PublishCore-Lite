using Microsoft.AspNetCore.Mvc.RazorPages;
using Microsoft.Extensions.Options;
using PublishCoreLite.Domain.Entities;

namespace PublishCoreLite.Web.Pages;

public class AboutModel : PageModel
{
    public string SiteName { get; private set; } = string.Empty;

    public AboutModel(IOptions<SiteSettings> settings)
    {
        SiteName = settings.Value.SiteName;
    }

    public void OnGet() { }
}
