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
    public DonorCriteria Donor { get; set; }
    public MaterialCriteria Material { get; set; }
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
