using System.ComponentModel;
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
    [Description("Donor filters, including clinical and project information.")]
    public DonorsCriteria Donor { get; set; }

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

    [Description("Simple mutation (SM) filters.")]
    public SmCriteria Sm { get; set; }

    [Description("Copy number variant (CNV) filters.")]
    public CnvCriteria Cnv { get; set; }

    [Description("Copy number profile filters for chromosome arms.")]
    public CnvpCriteria CnvProfile { get; set; }

    [Description("Structural variant (SV) filters.")]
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
    [Description("Donor filters, including clinical and project information.")]
    public DonorCriteria Donor { get; set; }


    internal override IndicesSearchCriteria ToIndicesCriteria()
    {
        var criteria = base.ToIndicesCriteria();

        criteria.Donor = Donor?.ToIndicesCriteria();

        return criteria;
    }
}
