namespace HospitalManagement.Domain.Common
{
    public enum AppointmentStatus
    {
        Scheduled = 1,
        Completed = 2,
        Cancelled = 3,
        NoShow = 4
    }

    public enum Gender
    {
        Male = 1,
        Female = 2,
        Other = 3
    }

    public enum RefillStatus
    {
        None = 1,
        Available = 2,
        Completed = 3
    }

    public enum BloodType
    {
        APositive = 1,
        ANegative = 2,
        BPositive = 3,
        BNegative = 4,
        ABPositive = 5,
        ABNegative = 6,
        OPositive = 7,
        ONegative = 8,
        Unknown = 9
    }
}
