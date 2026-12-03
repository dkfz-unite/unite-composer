namespace Unite.Composer.Web.Controllers.Domain.Proteins;

internal static class ProteinsMcpDescription
{
    public const string Search = "Search proteins in projects the signed-in user can access. Returns the total and one page of matches.";
    public const string Stats = "Count matching proteins and report which kinds of data are available across them.";
    public const string Status = "Check whether protein indexing has finished. Returns true when no protein indexing tasks remain.";
}
