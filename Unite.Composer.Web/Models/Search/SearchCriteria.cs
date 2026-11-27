using IndicesSearchCriteria = Unite.Indices.Search.Services.Filters.Criteria.SearchCriteria;

namespace Unite.Composer.Web.Models.Search;

public abstract record SearchCriteria
{
    public int From { get; set; }
    public int Size { get; set; }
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
