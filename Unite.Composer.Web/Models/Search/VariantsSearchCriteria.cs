using Unite.Composer.Web.Models.Search.Base.Donors;
using Unite.Composer.Web.Models.Search.Base.Genes;
using Unite.Composer.Web.Models.Search.Base.Images;
using Unite.Composer.Web.Models.Search.Base.Proteins;
using Unite.Composer.Web.Models.Search.Base.Specimens;
using Unite.Composer.Web.Models.Search.Base.Variants;

using IndicesSearchCriteria = Unite.Indices.Search.Services.Filters.Criteria.SearchCriteria;

namespace Unite.Composer.Web.Models.Search;

public abstract record VariantsSearchCriteria : SearchCriteria
{
    public DonorCriteria Donor { get; set; }
    public MrImageCriteria Mr { get; set; }
    public MaterialCriteria Material { get; set; }
    public LineCriteria Line { get; set; }
    public OrganoidCriteria Organoid { get; set; }
    public XenograftCriteria Xenograft { get; set; }
    public GeneCriteria Gene { get; set; }
    public ProteinCriteria Protein { get; set; }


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

        return criteria;
    }
}

public record SmsSearchCriteria : VariantsSearchCriteria
{
    public SmCriteria Sm { get; set; }


    internal override IndicesSearchCriteria ToIndicesCriteria()
    {
        var criteria = base.ToIndicesCriteria();

        criteria.Sm = Sm?.ToIndicesCriteria();

        return criteria;
    }
}

public record CnvsSearchCriteria : VariantsSearchCriteria
{
    public CnvCriteria Cnv { get; set; }


    internal override IndicesSearchCriteria ToIndicesCriteria()
    {
        var criteria = base.ToIndicesCriteria();

        criteria.Cnv = Cnv?.ToIndicesCriteria();

        return criteria;
    }
}

public record SvsSearchCriteria : VariantsSearchCriteria
{
    public SvCriteria Sv { get; set; }


    internal override IndicesSearchCriteria ToIndicesCriteria()
    {
        var criteria = base.ToIndicesCriteria();

        criteria.Sv = Sv?.ToIndicesCriteria();

        return criteria;
    }
}

public record SmsNestedSearchCriteria : SearchCriteria
{
    public SmCriteria Sm { get; set; }


    internal override IndicesSearchCriteria ToIndicesCriteria()
    {
        var criteria = base.ToIndicesCriteria();

        criteria.Sm = Sm?.ToIndicesCriteria();

        return criteria;
    }
}

public record CnvsNestedSearchCriteria : SearchCriteria
{
    public CnvCriteria Cnv { get; set; }


    internal override IndicesSearchCriteria ToIndicesCriteria()
    {
        var criteria = base.ToIndicesCriteria();

        criteria.Cnv = Cnv?.ToIndicesCriteria();

        return criteria;
    }
}

public record SvsNestedSearchCriteria : SearchCriteria
{
    public SvCriteria Sv { get; set; }


    internal override IndicesSearchCriteria ToIndicesCriteria()
    {
        var criteria = base.ToIndicesCriteria();

        criteria.Sv = Sv?.ToIndicesCriteria();

        return criteria;
    }
}
