using System.ComponentModel;

namespace Landing.Domain.Enums;

public enum FormCategory
{
    [Description("فرم‌های فراخوان (Call for Proposals)")]
    Calls = 1,
    [Description("فرم‌های سرمایه‌گذاری (Annuity / Investment)")]
    Annuity = 2,
    [Description("فرم‌های تسهیلات (Facilities)")]
    Facilities = 3,
    [Description("فرم‌های ضمانت‌نامه (Guaranty)")]
    Guaranty  = 4,
}

