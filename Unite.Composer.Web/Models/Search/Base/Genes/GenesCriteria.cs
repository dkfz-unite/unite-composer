using System.ComponentModel;
using Unite.Indices.Search.Services.Filters.Criteria;

using IndicesGeneCriteria = Unite.Indices.Search.Services.Filters.Base.Genes.Criteria.GeneCriteria;

namespace Unite.Composer.Web.Models.Search.Base.Genes;

public record GenesCriteria : GeneCriteria
{
    [Description("Whether simple mutations affect the gene.")]
    public BoolCriteria HasSms { get; set; }

    [Description("Whether copy number variants affect the gene.")]
    public BoolCriteria HasCnvs { get; set; }

    [Description("Whether copy number profile data is available for the gene.")]
    public BoolCriteria HasCnvps { get; set; }

    [Description("Whether structural variants affect the gene.")]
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
