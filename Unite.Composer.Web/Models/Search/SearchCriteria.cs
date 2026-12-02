using System.ComponentModel;
using IndicesSearchCriteria = Unite.Indices.Search.Services.Filters.Criteria.SearchCriteria;

namespace Unite.Composer.Web.Models.Search;

public abstract record SearchCriteria
{
    [Description("Zero-based index of the first search result to return. Defaults to 0.")]
    public int From { get; set; }

    [Description("Maximum number of search results to return in this page. Defaults to 20.")]
    public int Size { get; set; }

    [Description("Free-text query. Prefer structured filters for known fields.")]
    public string Query { get; set; }


    public SearchCriteria()
    {
        From = 0;
        Size = 20;
        Query = null;
    }


    internal virtual IndicesSearchCriteria ToIndicesCriteria()
    {
        return new IndicesSearchCriteria
        {
            From = From,
            Size = Size,
            Term = Query
        };
    }
}
