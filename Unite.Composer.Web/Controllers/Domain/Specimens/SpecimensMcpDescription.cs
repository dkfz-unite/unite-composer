namespace Unite.Composer.Web.Controllers.Domain.Specimens;

internal static class SpecimensMcpDescription
{
    private const string SearchDescription = " Returns the total and one page of matches from projects the signed-in user can access.";

    public const string MaterialsSearch = "Search materials." + SearchDescription;
    public const string MaterialsStats = "Count matching materials and report which kinds of data are available across them.";

    public const string LinesSearch = "Search cell lines." + SearchDescription;
    public const string LinesStats = "Count matching cell lines and report which kinds of data are available across them.";

    public const string OrganoidsSearch = "Search organoids." + SearchDescription;
    public const string OrganoidsStats = "Count matching organoids and report which kinds of data are available across them.";

    public const string XenograftsSearch = "Search xenografts." + SearchDescription;
    public const string XenograftsStats = "Count matching xenografts and report which kinds of data are available across them.";

    public const string Status = "Check whether specimen indexing has finished. Returns true when no specimen indexing tasks remain.";
}
