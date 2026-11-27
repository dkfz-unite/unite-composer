using Unite.Indices.Search.Services.Filters.Criteria;

using IndicesDonorCriteria = Unite.Indices.Search.Services.Filters.Base.Donors.Criteria.DonorCriteria;

namespace Unite.Composer.Web.Models.Search.Base.Donors;

public record DonorCriteria : DonorNavCriteria
{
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


    internal override IndicesDonorCriteria ToIndicesCriteria()
    {
        var criteria = base.ToIndicesCriteria();

        criteria.Sex = Sex;
        criteria.Age = Age;
        criteria.Diagnosis = Diagnosis;
        criteria.PrimarySite = PrimarySite;
        criteria.Localization = Localization;
        criteria.VitalStatus = VitalStatus;
        criteria.VitalStatusChangeDay = VitalStatusChangeDay;
        criteria.ProgressionStatus = ProgressionStatus;
        criteria.ProgressionStatusChangeDay = ProgressionStatusChangeDay;

        criteria.Therapy = Therapy;

        criteria.MtaProtected = MtaProtected;
        criteria.Project = Project;
        criteria.Study = Study;

        return criteria;
    }
}
