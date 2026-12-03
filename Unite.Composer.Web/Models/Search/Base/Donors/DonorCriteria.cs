using System.ComponentModel;
using Unite.Indices.Search.Services.Filters.Criteria;

using IndicesDonorCriteria = Unite.Indices.Search.Services.Filters.Base.Donors.Criteria.DonorCriteria;

namespace Unite.Composer.Web.Models.Search.Base.Donors;

public record DonorCriteria
{
    [Description("Internal UNITE donor ID.")]
    public ValuesCriteria<int> Id { get; set; }

    [Description("External donor ID supplied with the submission, such as D01.")]
    public ValuesCriteria<string> ReferenceId { get; set; }

    [Description("Biological sex. Values are Male, Female, and Other.")]
    public ValuesCriteria<string> Sex { get; set; }

    [Description("Age at enrollment in years.")]
    public RangeCriteria<int?> Age { get; set; }

    [Description("Clinical diagnosis, such as Glioblastoma.")]
    public ValuesCriteria<string> Diagnosis { get; set; }

    [Description("Primary tumor site, such as Brain.")]
    public ValuesCriteria<string> PrimarySite { get; set; }

    [Description("Tumor location within the primary site, such as Frontal Lobe.")]
    public ValuesCriteria<string> Localization { get; set; }

    [Description("Vital status. Use true for alive or false for deceased.")]
    public BoolCriteria VitalStatus { get; set; }

    [Description("Days from enrollment to the latest vital status update.")]
    public RangeCriteria<int?> VitalStatusChangeDay { get; set; }

    [Description("Disease progression after treatment. Use true for progressing or false for no progression.")]
    public BoolCriteria ProgressionStatus { get; set; }

    [Description("Days from treatment start to the latest progression status update.")]
    public RangeCriteria<int?> ProgressionStatusChangeDay { get; set; }

    [Description("Name of a therapy the donor received, such as Radiotherapy.")]
    public ValuesCriteria<string> Therapy { get; set; }

    [Description("Whether donor data is subject to a material transfer agreement (MTA).")]
    public BoolCriteria MtaProtected { get; set; }

    [Description("Project name. The search applies the caller's project access.")]
    public ValuesCriteria<string> Project { get; set; }

    [Description("Study name.")]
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
