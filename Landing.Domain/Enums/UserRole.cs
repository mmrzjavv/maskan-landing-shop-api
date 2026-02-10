using System.ComponentModel;
namespace Landing.Domain.Enums;
public enum UserRole
{
    [Description("Human Resources")]
    HumanResources = 1,
    [Description("Support Specialist")]
    SupportSpecialist = 2,
    [Description("Support Supervisor")]
    SupportSupervisor = 3,
    [Description("System Administrator")]
    SystemAdministrator = 4,
    [Description("Public Relations Writer")]
    PublicRelationsWriter = 5,
    [Description("Investment section")]
    InvestmentSection = 6,
    [Description("Evaluation section")]
    EvaluationSection = 7,
}