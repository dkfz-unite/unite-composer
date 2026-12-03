using Unite.Composer.Download.Models;

namespace Unite.Composer.Web.Models;

public record BulkDownloadModel<TSearchCriteria>
{
    public TSearchCriteria Criteria { get; set; }
    public DataTypesCriteria Data { get; set; }
}
