namespace Unite.Composer.Web.Controllers.Domain.Images;

internal static class ImagesMcpDescription
{
    public const string Search = "Search MR images in projects the signed-in user can access. Returns the total and one page of matches.";
    public const string Stats = "Count matching MR images and report which kinds of data are available across them.";
    public const string Status = "Check whether image indexing has finished. Returns true when no image indexing tasks remain.";
}
