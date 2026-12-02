namespace Unite.Composer.Web.Controllers.Domain.Variants;

internal static class VariantsMcpDescription
{
    private const string SearchDescription = " Returns the total and one page of matches from projects the signed-in user can access.";

    public const string SmsSearch = "Search simple mutations (SMs)." + SearchDescription;
    public const string SmsStats = "Count matching simple mutations (SMs) and report which kinds of data are available across them.";
    public const string SmsStatus = "Check whether simple mutation indexing has finished. Returns true when no simple mutation indexing tasks remain.";

    public const string CnvsSearch = "Search copy number variants (CNVs)." + SearchDescription;
    public const string CnvsStats = "Count matching copy number variants (CNVs) and report which kinds of data are available across them.";
    public const string CnvsStatus = "Check whether copy number variant indexing has finished. Returns true when no copy number variant indexing tasks remain.";

    public const string SvsSearch = "Search structural variants (SVs)." + SearchDescription;
    public const string SvsStats = "Count matching structural variants (SVs) and report which kinds of data are available across them.";
    public const string SvsStatus = "Check whether structural variant indexing has finished. Returns true when no structural variant indexing tasks remain.";
}
