using System.ComponentModel.DataAnnotations;

namespace Stage.Backend.Contracts;

/// <summary>Credentials used to open a session.</summary>
public sealed record LoginRequest
{
    [Required, StringLength(50, MinimumLength = 1)]
    public required string Login { get; init; }

    [Required, StringLength(256, MinimumLength = 1)]
    public required string Password { get; init; }
}

/// <summary>Information required to create a user account.</summary>
public sealed record CreateUserRequest
{
    [Required, StringLength(50, MinimumLength = 3)]
    public required string Login { get; init; }

    [Required, StringLength(80, MinimumLength = 1)]
    public required string Name { get; init; }

    [StringLength(80)]
    public string? FirstName { get; init; }

    [EmailAddress, StringLength(150)]
    public string? Email { get; init; }

    [StringLength(20)]
    public string? Phone { get; init; }

    [Range(1, int.MaxValue)]
    public required int RoleId { get; init; }

    [Required, StringLength(256, MinimumLength = 12)]
    public required string Password { get; init; }
}

/// <summary>Fields that an administrator can edit on a user account.</summary>
public sealed record UpdateUserRequest
{
    [Required, StringLength(50, MinimumLength = 3)]
    public required string Login { get; init; }

    [Required, StringLength(80, MinimumLength = 1)]
    public required string Name { get; init; }

    [StringLength(80)]
    public string? FirstName { get; init; }

    [EmailAddress, StringLength(150)]
    public string? Email { get; init; }

    [StringLength(20)]
    public string? Phone { get; init; }

    [StringLength(256, MinimumLength = 12)]
    public string? NewPassword { get; init; }
}

/// <summary>Whether an account may sign in.</summary>
public sealed record SetUserStatusRequest(bool IsActive);

/// <summary>Profile fields and roles to confirm while activating a pending user.</summary>
public sealed record ActivateUserRequest
{
    [Required, StringLength(50, MinimumLength = 3)]
    public required string Login { get; init; }

    [Required, StringLength(80, MinimumLength = 1)]
    public required string Name { get; init; }

    [StringLength(80)]
    public string? FirstName { get; init; }

    [EmailAddress, StringLength(150)]
    public string? Email { get; init; }

    [StringLength(20)]
    public string? Phone { get; init; }

    [Required]
    public required int[] RoleIds { get; init; }
}

/// <summary>The role identifiers to assign to a user, replacing current assignments.</summary>
public sealed record AssignRolesRequest
{
    [Required]
    public required int[] RoleIds { get; init; }
}

public sealed record ChangePasswordRequest
{
    [Required, StringLength(256, MinimumLength = 12)]
    public required string CurrentPassword { get; init; }

    [Required, StringLength(256, MinimumLength = 12)]
    public required string NewPassword { get; init; }

    [Required, Compare(nameof(NewPassword))]
    public required string NewPasswordConfirmation { get; init; }
}

public sealed record ResetPasswordRequest
{
    [Required, StringLength(256, MinimumLength = 12)]
    public required string NewPassword { get; init; }

    [Required, Compare(nameof(NewPassword))]
    public required string NewPasswordConfirmation { get; init; }
}

public sealed record RequestAccountDeletionRequest
{
    [Required, StringLength(256, MinimumLength = 1)]
    public required string Password { get; init; }
}

/// <summary>A user account visible to administrators.</summary>
public sealed record UserResponse(
    int Id,
    string Login,
    string Name,
    string? FirstName,
    string? Email,
    string? Phone,
    bool IsActive,
    int FailedLoginAttempts,
    bool IsLocked,
    DateTimeOffset CreatedAt,
    DateTimeOffset? LastLoginAt,
    IReadOnlyList<string> Roles,
    IReadOnlyList<string>? Permissions = null,
    DateTimeOffset? DeletionRequestedAt = null,
    DateTimeOffset? DeletionScheduledFor = null,
    DateTimeOffset? AnonymizedAt = null);

/// <summary>A role available for user assignment.</summary>
public sealed record RoleResponse(
    int Id,
    string Code,
    string? Label,
    string? Description,
    IReadOnlyList<string>? PermissionCodes = null,
    int AssignedUserCount = 0,
    bool IsSystem = false);

public sealed record PermissionResponse(
    string Code,
    string Module,
    string Action,
    string Label);

public sealed record SaveRoleRequest
{
    [Required, StringLength(20, MinimumLength = 2), RegularExpression("^[A-Z][A-Z0-9_]{1,19}$")]
    public required string Code { get; init; }

    [Required, StringLength(60, MinimumLength = 1)]
    public required string Label { get; init; }

    [StringLength(255)]
    public string? Description { get; init; }

    [Required]
    public required string[] PermissionCodes { get; init; }
}

/// <summary>The authenticated identity returned after a successful sign-in.</summary>
public sealed record AuthenticatedUserResponse(
    int Id,
    string Login,
    string Name,
    string? FirstName,
    IReadOnlyList<string> Roles,
    IReadOnlyList<string>? Permissions = null);

/// <summary>A bearer session token and its expiration time.</summary>
public sealed record SessionResponse(
    string AccessToken,
    string TokenType,
    DateTimeOffset ExpiresAt,
    AuthenticatedUserResponse User);

/// <summary>Confirmation that a new account is waiting for administrator activation.</summary>
public sealed record RegistrationResponse(int Id, string Login, string Status);

/// <summary>Fields used to create an accounting exercise and its monthly periods.</summary>
public sealed record CreateAccountingExerciseRequest
{
    [Required, StringLength(10, MinimumLength = 1)]
    public required string Code { get; init; }

    [StringLength(60)]
    public string? Label { get; init; }

    public required DateOnly StartDate { get; init; }

    public required DateOnly EndDate { get; init; }

    public bool IsActive { get; init; } = true;
}

/// <summary>The requested open or closed state of an accounting period.</summary>
public sealed record SetAccountingPeriodStatusRequest(bool IsOpen);

/// <summary>A monthly period belonging to an accounting exercise.</summary>
public sealed record AccountingPeriodResponse(
    int Id,
    int Number,
    DateOnly StartDate,
    DateOnly EndDate,
    string Status,
    int EntryCount,
    int ProvisionalEntryCount);

/// <summary>An accounting exercise and its generated monthly periods.</summary>
public sealed record AccountingExerciseResponse(
    int Id,
    string Code,
    string? Label,
    DateOnly StartDate,
    DateOnly EndDate,
    string Status,
    DateTimeOffset? LockedAt,
    string? LockedBy,
    int ProvisionalEntryCount,
    IReadOnlyList<AccountingPeriodResponse> Periods);
