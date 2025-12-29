using System;
using System.Collections.Generic;

namespace ManuScriptNumber.Models;

public partial class Journal
{
    public int JournalId { get; set; }

    public string JournalName { get; set; } = null!;

    public string? JournalType { get; set; }

    public string? TypeOfPaper { get; set; }

    public DateTime? CreatedDate { get; set; }

    public bool? IsActive { get; set; }

    public DateTime? UpdatedDate { get; set; }

    public virtual ICollection<CommunicationRequest> CommunicationRequests { get; set; } = new List<CommunicationRequest>();
}
