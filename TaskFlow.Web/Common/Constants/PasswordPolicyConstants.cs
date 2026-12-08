namespace TaskFlow.Web.Common.Constants;

public static class PasswordPolicyConstants
{
    public const int RequiredLength = 8;
    public const int RequiredUniqueChars = 1;

    public const bool RequireDigit = true;
    public const bool RequireLowercase = true;
    public const bool RequireNonAlphanumeric = true;
    public const bool RequireUppercase = true;
}
