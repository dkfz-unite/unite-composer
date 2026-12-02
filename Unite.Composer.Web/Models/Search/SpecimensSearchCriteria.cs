using System.ComponentModel;
using Unite.Composer.Web.Models.Extensions;
using Unite.Composer.Web.Models.Search.Base;
using Unite.Composer.Web.Models.Search.Base.Donors;
using Unite.Composer.Web.Models.Search.Base.Genes;
using Unite.Composer.Web.Models.Search.Base.Images;
using Unite.Composer.Web.Models.Search.Base.Proteins;
using Unite.Composer.Web.Models.Search.Base.Specimens;
using Unite.Composer.Web.Models.Search.Base.Variants;
using Unite.Indices.Entities.Basic.Specimens.Constants;
using Unite.Indices.Search.Services.Filters.Criteria;

using IndicesSearchCriteria = Unite.Indices.Search.Services.Filters.Criteria.SearchCriteria;
using IndicesSpecimensCriteria = Unite.Indices.Search.Services.Filters.Base.Specimens.Criteria.SpecimensCriteria;

namespace Unite.Composer.Web.Models.Search;

public abstract record SpecimensSearchCriteria : SearchCriteria
{
    [Description("Donor filters, including clinical and project information.")]
    public DonorCriteria Donor { get; set; }

    [Description("Magnetic resonance (MR) image filters.")]
    public MrImageCriteria Mr { get; set; }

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
        criteria.Gene = Gene?.ToIndicesCriteria();
        criteria.Protein = Protein?.ToIndicesCriteria();
        criteria.Sm = Sm?.ToIndicesCriteria();
        criteria.Cnv = Cnv?.ToIndicesCriteria();
        criteria.CnvProfile = CnvProfile?.ToIndicesCriteria();
        criteria.Sv = Sv?.ToIndicesCriteria();

        return criteria;
    }


    internal static IndicesSpecimensCriteria CreateSpecimenCriteria(string type, IDataCriteria data = null)
    {
        var criteria = new IndicesSpecimensCriteria
        {
            SpecimenType = new ValuesCriteria<string>([type])
        };

        data?.MapToIndicesCriteria(criteria);

        return criteria;
    }
}

public record MaterialsSearchCriteria : SpecimensSearchCriteria
{
    [Description("Material specimen filters.")]
    public MaterialsCriteria Material { get; set; }


    internal override IndicesSearchCriteria ToIndicesCriteria()
    {
        var criteria = base.ToIndicesCriteria();

        criteria.Material = Material?.ToIndicesMaterialCriteria();
        criteria.Specimen = CreateSpecimenCriteria(SpecimenType.Material, Material);

        return criteria;
    }
}

public record LinesSearchCriteria : SpecimensSearchCriteria
{
    [Description("Cell line specimen filters.")]
    public LinesCriteria Line { get; set; }


    internal override IndicesSearchCriteria ToIndicesCriteria()
    {
        var criteria = base.ToIndicesCriteria();

        criteria.Line = Line?.ToIndicesLineCriteria();
        criteria.Specimen = CreateSpecimenCriteria(SpecimenType.Line, Line);

        return criteria;
    }
}

public record OrganoidsSearchCriteria : SpecimensSearchCriteria
{
    [Description("Organoid specimen filters.")]
    public OrganoidsCriteria Organoid { get; set; }


    internal override IndicesSearchCriteria ToIndicesCriteria()
    {
        var criteria = base.ToIndicesCriteria();

        criteria.Organoid = Organoid?.ToIndicesOrganoidCriteria();
        criteria.Specimen = CreateSpecimenCriteria(SpecimenType.Organoid, Organoid);

        return criteria;
    }
}

public record XenograftsSearchCriteria : SpecimensSearchCriteria
{
    [Description("Xenograft specimen filters.")]
    public XenograftsCriteria Xenograft { get; set; }


    internal override IndicesSearchCriteria ToIndicesCriteria()
    {
        var criteria = base.ToIndicesCriteria();

        criteria.Xenograft = Xenograft?.ToIndicesXenograftCriteria();
        criteria.Specimen = CreateSpecimenCriteria(SpecimenType.Xenograft, Xenograft);

        return criteria;
    }
}

public record MaterialsNestedSearchCriteria : SearchCriteria
{
    [Description("Material specimen filters.")]
    public MaterialCriteria Material { get; set; }


    internal override IndicesSearchCriteria ToIndicesCriteria()
    {
        var criteria = base.ToIndicesCriteria();

        criteria.Material = Material?.ToIndicesMaterialCriteria();
        criteria.Specimen = SpecimensSearchCriteria.CreateSpecimenCriteria(SpecimenType.Material);

        return criteria;
    }
}

public record LinesNestedSearchCriteria : SearchCriteria
{
    [Description("Cell line specimen filters.")]
    public LineCriteria Line { get; set; }


    internal override IndicesSearchCriteria ToIndicesCriteria()
    {
        var criteria = base.ToIndicesCriteria();

        criteria.Line = Line?.ToIndicesLineCriteria();
        criteria.Specimen = SpecimensSearchCriteria.CreateSpecimenCriteria(SpecimenType.Line);

        return criteria;
    }
}

public record OrganoidsNestedSearchCriteria : SearchCriteria
{
    [Description("Organoid specimen filters.")]
    public OrganoidCriteria Organoid { get; set; }


    internal override IndicesSearchCriteria ToIndicesCriteria()
    {
        var criteria = base.ToIndicesCriteria();

        criteria.Organoid = Organoid?.ToIndicesOrganoidCriteria();
        criteria.Specimen = SpecimensSearchCriteria.CreateSpecimenCriteria(SpecimenType.Organoid);

        return criteria;
    }
}

public record XenograftsNestedSearchCriteria : SearchCriteria
{
    [Description("Xenograft specimen filters.")]
    public XenograftCriteria Xenograft { get; set; }


    internal override IndicesSearchCriteria ToIndicesCriteria()
    {
        var criteria = base.ToIndicesCriteria();

        criteria.Xenograft = Xenograft?.ToIndicesXenograftCriteria();
        criteria.Specimen = SpecimensSearchCriteria.CreateSpecimenCriteria(SpecimenType.Xenograft);

        return criteria;
    }
}
