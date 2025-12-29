using System;
using System.Collections.Generic;

namespace ManuScriptNumber.Models;

public partial class PasswordReset
{
    public int PasswordResetPk { get; set; }

    public string? EmailId { get; set; }

    public int? UserId { get; set; }

    public string? Token { get; set; }

    public DateTime? Cdate { get; set; }

    public string? Ip { get; set; }

    public DateTime? TokenExpireTime { get; set; }

    public bool? IsActive { get; set; }
}
