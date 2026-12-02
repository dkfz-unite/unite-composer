using Unite.Composer.Web.Models.Search.Base.Donors;
using Unite.Composer.Web.Models.Search.Base.Genes;
using Unite.Composer.Web.Models.Search.Base.Images;
using Unite.Composer.Web.Models.Search.Base.Proteins;
using Unite.Composer.Web.Models.Search.Base.Specimens;
using Unite.Composer.Web.Models.Search.Base.Variants;

using IndicesSearchCriteria = Unite.Indices.Search.Services.Filters.Criteria.SearchCriteria;

namespace Unite.Composer.Web.Models.Search;

public record DonorsSearchCriteria : SearchCriteria
{
    public DonorsCriteria Donor { get; set; }
    public MrImageCriteria Mr { get; set; }
    public MaterialCriteria Material { get; set; }
    public LineCriteria Line { get; set; }
    public OrganoidCriteria Organoid { get; set; }
    public XenograftCriteria Xenograft { get; set; }
    public GeneCriteria Gene { get; set; }
    public ProteinCriteria Protein { get; set; }
    public SmCriteria Sm { get; set; }
    public CnvCriteria Cnv { get; set; }
    public CnvpCriteria CnvProfile { get; set; }
    public SvCriteria Sv { get; set; }


    internal override IndicesSearchCriteria ToIndicesCriteria()
    {
        var criteria = base.ToIndicesCriteria();

        criteria.Donor = Donor?.ToIndicesCriteria();
        criteria.Mr = Mr?.ToIndicesMrCriteria();
        criteria.Material = Material?.ToIndicesMaterialCriteria();
        criteria.Line = Line?.ToIndicesLineCriteria();
        criteria.Organoid = Organoid?.ToIndicesOrganoidCriteria();
        criteria.Xenograft = Xenograft?.ToIndicesXenograftCriteria();
        criteria.Gene = Gene?.ToIndicesCriteria();
        criteria.Protein = Protein?.ToIndicesCriteria();
        criteria.Sm = Sm?.ToIndicesCriteria();
        criteria.Cnv = Cnv?.ToIndicesCriteria();
        criteria.CnvProfile = CnvProfile?.ToIndicesCriteria();
        criteria.Sv = Sv?.ToIndicesCriteria();

        return criteria;
    }
}

public record DonorsNestedSearchCriteria : SearchCriteria
{
    public DonorCriteria Donor { get; set; }


    internal override IndicesSearchCriteria ToIndicesCriteria()
    {
        var criteria = base.ToIndicesCriteria();

        criteria.Donor = Donor?.ToIndicesCriteria();

        return criteria;
    }
}
