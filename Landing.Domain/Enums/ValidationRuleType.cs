namespace Landing.Domain.Enums;

public enum ValidationRuleType
{
    MinLength = 1,
    MaxLength = 2,
    RegexPattern = 3,
    MinValue = 4,
    MaxValue = 5,
    AllowedExtensions = 6,
    MaxFileSizeMb = 7
}

