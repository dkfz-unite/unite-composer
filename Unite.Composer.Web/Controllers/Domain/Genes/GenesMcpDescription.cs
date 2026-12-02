namespace Unite.Composer.Web.Controllers.Domain.Genes;

internal static class GenesMcpDescription
{
    public const string Search = "Search genes in projects the signed-in user can access. Returns the total and one page of matches.";
    public const string Stats = "Count matching genes and report which kinds of data are available across them.";
    public const string Status = "Check whether gene indexing has finished. Returns true when no gene indexing tasks remain.";
}
