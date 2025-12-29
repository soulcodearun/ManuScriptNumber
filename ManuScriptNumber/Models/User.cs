using System;
using System.Collections.Generic;

namespace ManuScriptNumber.Models;

public partial class User
{
    public int Id { get; set; }

    public string UserId { get; set; } = null!;

    public byte[] PasswordHash { get; set; } = null!;

    public byte[] Salt { get; set; } = null!;

    public DateTime? CreatedAt { get; set; }

    public string? EMail { get; set; }

    public string? PasswordResetToken { get; set; }

    public DateTime? PasswordResetExpiry { get; set; }

    public bool? IsVerified { get; set; }
}
