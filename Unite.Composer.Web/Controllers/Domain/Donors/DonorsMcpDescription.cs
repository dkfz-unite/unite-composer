namespace Unite.Composer.Web.Controllers.Domain.Donors;

internal static class DonorsMcpDescription
{
    public const string Search =
        "Search UNITE donors in projects the signed-in user can access. Returns the total and one page of matching donors. " +
        "Specimen and mutation filters together must match the same specimen.";

    public const string Stats =
        "Count matching donors and report which kinds of data are available across them. Uses the signed-in user's project access.";

    public const string Status =
        "Check whether donor indexing has finished. Returns true when no donor indexing tasks remain.";
}
