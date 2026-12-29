namespace DharmaPatro.ViewModels;

public class TopbarViewModel
{
    public string PanelLabel { get; set; } = "";
    public string ActiveLabel { get; set; } = "";
    public int NotifUnread { get; set; }
    public bool NotifAsLink { get; set; } = true;
    public bool LogoutViaModal { get; set; }
    public string HelpUrl { get; set; } = "/Account/Profile";
}