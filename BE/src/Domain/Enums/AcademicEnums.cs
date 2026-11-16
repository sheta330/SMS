namespace SMS.Domain.Enums;

public enum GradeStage
{
    Primary = 1,      // المرحلة الابتدائية
    Preparatory = 2,  // المرحلة الإعدادية
    Secondary = 3     // المرحلة الثانوية
}

public enum TermType
{
    First = 1,   // الفصل الدراسي الأول
    Second = 2   // الفصل الدراسي الثاني
}

public enum AdmissionStatus
{
    Pending = 1,
    Approved = 2,
    Rejected = 3,
    Cancelled = 4
}

public enum Gender
{
    Male = 1,
    Female = 2
}

public enum StudentStatus
{
    Active = 1,
    Suspended = 2,
    Transferred = 3,
    Graduated = 4
}
