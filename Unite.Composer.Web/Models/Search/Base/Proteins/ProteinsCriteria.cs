using System.ComponentModel;
using Unite.Indices.Search.Services.Filters.Criteria;

using IndicesProteinCriteria = Unite.Indices.Search.Services.Filters.Base.Proteins.Criteria.ProteinCriteria;

namespace Unite.Composer.Web.Models.Search.Base.Proteins;

public record ProteinsCriteria : ProteinCriteria
{
    [Description("Whether simple mutations affect the protein.")]
    public BoolCriteria HasSms { get; set; }

    [Description("Whether copy number variants affect the protein.")]
    public BoolCriteria HasCnvs { get; set; }

    [Description("Whether copy number profile data is available for the protein.")]
    public BoolCriteria HasCnvps { get; set; }

    [Description("Whether structural variants affect the protein.")]
    public BoolCriteria HasSvs { get; set; }


    internal override IndicesProteinCriteria ToIndicesCriteria()
    {
        var criteria = base.ToIndicesCriteria();

        criteria.HasSms = HasSms;
        criteria.HasCnvs = HasCnvs;
        criteria.HasCnvps = HasCnvps;
        criteria.HasSvs = HasSvs;

        return criteria;
    }
}
