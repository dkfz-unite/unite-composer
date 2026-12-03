using System.ComponentModel;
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
    [Description("Donor filters, including clinical and project information.")]
    public DonorCriteria Donor { get; set; }

    [Description("Magnetic resonance (MR) image filters.")]
    public MrImageCriteria Mr { get; set; }

    [Description("Material specimen filters.")]
    public MaterialCriteria Material { get; set; }

    [Description("Cell line specimen filters.")]
    public LineCriteria Line { get; set; }

    [Description("Organoid specimen filters.")]
    public OrganoidCriteria Organoid { get; set; }

    [Description("Xenograft specimen filters.")]
    public XenograftCriteria Xenograft { get; set; }

    [Description("Gene filters.")]
    public GeneCriteria Gene { get; set; }

    [Description("Protein filters.")]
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
    [Description("Simple mutation (SM) filters.")]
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
    [Description("Copy number variant (CNV) filters.")]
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
    [Description("Structural variant (SV) filters.")]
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
    [Description("Simple mutation (SM) filters.")]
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
    [Description("Copy number variant (CNV) filters.")]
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
    [Description("Structural variant (SV) filters.")]
    public SvCriteria Sv { get; set; }


    internal override IndicesSearchCriteria ToIndicesCriteria()
    {
        var criteria = base.ToIndicesCriteria();

        criteria.Sv = Sv?.ToIndicesCriteria();

        return criteria;
    }
}
