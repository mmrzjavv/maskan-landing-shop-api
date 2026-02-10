using System.ComponentModel;

namespace Landing.Domain.Enums;

/// <summary>
/// Product modules that can be enabled per tenant (client).
/// Used to activate Landing, Shopping, and/or Appointment based on what the client purchased.
/// </summary>
public enum Module
{
    [Description("Landing")]
    Landing = 1,

    [Description("Shopping")]
    Shopping = 2,

    [Description("Appointment")]
    Appointment = 3,
}
