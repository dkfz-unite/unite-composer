using System.ComponentModel;
using Unite.Composer.Web.Models.Extensions;
using Unite.Composer.Web.Models.Search.Base.Donors;
using Unite.Composer.Web.Models.Search.Base.Genes;
using Unite.Composer.Web.Models.Search.Base.Images;
using Unite.Composer.Web.Models.Search.Base.Proteins;
using Unite.Composer.Web.Models.Search.Base.Specimens;
using Unite.Composer.Web.Models.Search.Base.Variants;
using Unite.Indices.Entities.Basic.Images.Constants;
using Unite.Indices.Search.Services.Filters.Criteria;

using IndicesImagesCriteria = Unite.Indices.Search.Services.Filters.Base.Images.Criteria.ImagesCriteria;
using IndicesSearchCriteria = Unite.Indices.Search.Services.Filters.Criteria.SearchCriteria;

namespace Unite.Composer.Web.Models.Search;

public abstract record ImagesSearchCriteria : SearchCriteria
{
    [Description("Donor filters, including clinical and project information.")]
    public DonorCriteria Donor { get; set; }

    [Description("Material specimen filters.")]
    public MaterialCriteria Material { get; set; }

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
        criteria.Material = Material?.ToIndicesMaterialCriteria();
        criteria.Gene = Gene?.ToIndicesCriteria();
        criteria.Protein = Protein?.ToIndicesCriteria();
        criteria.Sm = Sm?.ToIndicesCriteria();
        criteria.Cnv = Cnv?.ToIndicesCriteria();
        criteria.CnvProfile = CnvProfile?.ToIndicesCriteria();
        criteria.Sv = Sv?.ToIndicesCriteria();

        return criteria;
    }
}

public record MrImagesSearchCriteria : ImagesSearchCriteria
{
    [Description("Magnetic resonance (MR) image filters.")]
    public MrImagesCriteria Mr { get; set; }


    internal override IndicesSearchCriteria ToIndicesCriteria()
    {
        var criteria = base.ToIndicesCriteria();

        criteria.Mr = Mr?.ToIndicesMrCriteria();
        criteria.Image = new IndicesImagesCriteria
        {
            ImageType = new ValuesCriteria<string>([ImageType.MR])
        };

        Mr?.MapToIndicesCriteria(criteria.Image);

        return criteria;
    }
}

public record MrImagesNestedSearchCriteria : SearchCriteria
{
    [Description("Magnetic resonance (MR) image filters.")]
    public MrImageCriteria Mr { get; set; }


    internal override IndicesSearchCriteria ToIndicesCriteria()
    {
        var criteria = base.ToIndicesCriteria();

        criteria.Mr = Mr?.ToIndicesMrCriteria();
        criteria.Image = new IndicesImagesCriteria
        {
            ImageType = new ValuesCriteria<string>([ImageType.MR])
        };

        return criteria;
    }
}
