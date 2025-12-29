using System;
using System.Collections.Generic;

namespace ManuScriptNumber.Models;

public partial class CommunicationRequest
{
    public int CommReqId { get; set; }

    public string Title { get; set; } = null!;

    public string? Abstract { get; set; }

    public string? SciAuditor { get; set; }

    public string? JournalType { get; set; }

    public string? TypeOfPaper { get; set; }

    public int? JournalId { get; set; }

    public string? ManuScriptNumber { get; set; }

    public string? ManuScriptAttachment { get; set; }

    public int? CreatedBy { get; set; }

    public DateTime? CreatedDate { get; set; }

    public bool? IsActive { get; set; }

    public bool? IsApproved { get; set; }

    public DateTime? ApprovedDate { get; set; }

    public bool? AprovedbyAuditor { get; set; }

    public DateTime? AprovedbyAuditorDate { get; set; }

    public virtual ICollection<AuthorContribution> AuthorContributions { get; set; } = new List<AuthorContribution>();

    public virtual ICollection<AuthorList> AuthorLists { get; set; } = new List<AuthorList>();

    public virtual ICollection<CommunicatingAuthor> CommunicatingAuthors { get; set; } = new List<CommunicatingAuthor>();

    public virtual Journal? Journal { get; set; }

    public virtual ICollection<QueryResponse> QueryResponses { get; set; } = new List<QueryResponse>();
}
