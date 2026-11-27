using Unite.Indices.Search.Services.Filters.Criteria;

using IndicesDonorCriteria = Unite.Indices.Search.Services.Filters.Base.Donors.Criteria.DonorCriteria;

namespace Unite.Composer.Web.Models.Search.Base.Donors;

public record DonorCriteria
{
    public ValuesCriteria<int> Id { get; set; }
    public ValuesCriteria<string> ReferenceId { get; set; }

    public ValuesCriteria<string> Sex { get; set; }
    public RangeCriteria<int?> Age { get; set; }
    public ValuesCriteria<string> Diagnosis { get; set; }
    public ValuesCriteria<string> PrimarySite { get; set; }
    public ValuesCriteria<string> Localization { get; set; }
    public BoolCriteria VitalStatus { get; set; }
    public RangeCriteria<int?> VitalStatusChangeDay { get; set; }
    public BoolCriteria ProgressionStatus { get; set; }
    public RangeCriteria<int?> ProgressionStatusChangeDay { get; set; }

    public ValuesCriteria<string> Therapy { get; set; }

    public BoolCriteria MtaProtected { get; set; }
    public ValuesCriteria<string> Project { get; set; }
    public ValuesCriteria<string> Study { get; set; }


    internal virtual IndicesDonorCriteria ToIndicesCriteria()
    {
        return new IndicesDonorCriteria
        {
            Id = Id,
            ReferenceId = ReferenceId,

            Sex = Sex,
            Age = Age,
            Diagnosis = Diagnosis,
            PrimarySite = PrimarySite,
            Localization = Localization,
            VitalStatus = VitalStatus,
            VitalStatusChangeDay = VitalStatusChangeDay,
            ProgressionStatus = ProgressionStatus,
            ProgressionStatusChangeDay = ProgressionStatusChangeDay,

            Therapy = Therapy,

            MtaProtected = MtaProtected,
            Project = Project,
            Study = Study
        };
    }
}
