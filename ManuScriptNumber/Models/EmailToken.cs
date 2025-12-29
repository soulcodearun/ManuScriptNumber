using System;
using System.Collections.Generic;

namespace ManuScriptNumber.Models;

public partial class EmailToken
{
    public int Id { get; set; }

    public string? UserId { get; set; }

    public string? Token { get; set; }

    public string? Type { get; set; }

    public DateTime? Expiry { get; set; }
}
