using Unite.Composer.Web.Models.Extensions;
using Unite.Indices.Search.Services.Filters.Criteria;

using IndicesImagesCriteria = Unite.Indices.Search.Services.Filters.Base.Images.Criteria.ImagesCriteria;

namespace Unite.Composer.Web.Models.Search.Base.Images;

public record MrImagesCriteria : MrImageCriteria, IDataCriteria
{
    public BoolCriteria HasExp { get; set; }
    public BoolCriteria HasExpSc { get; set; }
    public BoolCriteria HasSms { get; set; }
    public BoolCriteria HasCnvs { get; set; }
    public BoolCriteria HasCnvps { get; set; }
    public BoolCriteria HasSvs { get; set; }
    public BoolCriteria HasMeth { get; set; }
    public BoolCriteria HasProt { get; set; }


    internal override IndicesImagesCriteria ToIndicesImageCriteria()
    {
        var criteria = base.ToIndicesImageCriteria();

        this.MapToIndicesCriteria(criteria);

        return criteria;
    }
}
