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
    public DonorCriteria Donor { get; set; }
    public MrImageCriteria Mr { get; set; }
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
    public XenograftCriteria Xenograft { get; set; }


    internal override IndicesSearchCriteria ToIndicesCriteria()
    {
        var criteria = base.ToIndicesCriteria();

        criteria.Xenograft = Xenograft?.ToIndicesXenograftCriteria();
        criteria.Specimen = SpecimensSearchCriteria.CreateSpecimenCriteria(SpecimenType.Xenograft);

        return criteria;
    }
}
