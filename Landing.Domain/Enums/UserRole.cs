using System.ComponentModel;

namespace Landing.Domain.Enums;

/// <summary>
/// Role-based access for the management panel.
/// Roles are scoped by module: assign only roles for modules the tenant has purchased.
/// - Landing-only client: use Landing roles only.
/// - Landing + Shopping: use Landing and Shopping roles.
/// - All modules: use any combination; SystemAdministrator has full access to all enabled modules.
/// </summary>
public enum UserRole
{
    #region Landing module (clients who bought Landing)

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

    #endregion

    #region Shopping module (clients who bought Shopping)

    [Description("Shopping Administrator")]
    ShoppingAdmin = 10,

    [Description("Shopping Manager")]
    ShoppingManager = 11,

    [Description("Shopping Editor")]
    ShoppingEditor = 12,

    [Description("Shopping Viewer")]
    ShoppingViewer = 13,

    #endregion

    #region Appointment module (clients who bought Appointment)

    [Description("Appointment Administrator")]
    AppointmentAdmin = 20,

    [Description("Appointment Manager")]
    AppointmentManager = 21,

    [Description("Appointment Editor")]
    AppointmentEditor = 22,

    [Description("Appointment Viewer")]
    AppointmentViewer = 23,

    #endregion
}
