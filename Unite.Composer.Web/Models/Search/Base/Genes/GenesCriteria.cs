using Unite.Indices.Search.Services.Filters.Criteria;

using IndicesGeneCriteria = Unite.Indices.Search.Services.Filters.Base.Genes.Criteria.GeneCriteria;

namespace Unite.Composer.Web.Models.Search.Base.Genes;

public record GenesCriteria : GeneCriteria
{
    public BoolCriteria HasSms { get; set; }
    public BoolCriteria HasCnvs { get; set; }
    public BoolCriteria HasCnvps { get; set; }
    public BoolCriteria HasSvs { get; set; }


    internal override IndicesGeneCriteria ToIndicesCriteria()
    {
        var criteria = base.ToIndicesCriteria();

        criteria.HasSms = HasSms;
        criteria.HasCnvs = HasCnvs;
        criteria.HasCnvps = HasCnvps;
        criteria.HasSvs = HasSvs;

        return criteria;
    }
}
