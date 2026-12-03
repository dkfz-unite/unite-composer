namespace Unite.Composer.Web.Mcp;

internal static class SearchCriteriaDescription
{
    internal const string Usage =
        "Optional search criteria. Include only filters needed for the request. " +
        "A positive filter matches only records with a value for that field. Explicit false does not match missing values. " +
        "For lists, supply an array in value. Any listed value can match. Use the spelling and case shown for named options. " +
        "For ranges, supply a value object with from and/or to. Bounds are inclusive. For boolean filters, supply true or false in value. " +
        "Different filters are combined with AND. Use not: true to negate a filter. " +
        "Negating all filters in a related group can exclude records linked to a match for that group.";
}
