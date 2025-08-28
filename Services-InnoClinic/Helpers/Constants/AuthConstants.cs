namespace Services.InnoClinic.Helpers.Constants;

public static class AuthConstants
{
    public const string CLAIM_ACCOUNT_ID = "UserId";

    //Roles
    public const string ROLE_ADMIN = "Admin";
    public const string ROLE_RECEPTIONIST = "Receptionist";
    public const string ROLE_DOCTOR = "Doctor";
    public const string ROLE_PATIENT = "Patient";

    // Policies
    public const string POLICY_RECEPTIONIST = "ReceptionistOnly";
    public const string POLICY_DOCTOR = "DoctorsOnly";
    public const string POLICY_PATIENT = "PatientsOnly";
    public const string POLICY_USERID_REQUIRED = "RequireUserId";
    public const string POLICY_DOCTOR_RECEPTIONIST = "DoctorReceptionistOnly";
    //public const string POLICY_PATIENT_RECEPTIONIST = "PatientReceptionistOnly";
}
