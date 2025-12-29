using System;
using System.Collections.Generic;

namespace ManuScriptNumber.Models;

public partial class AuthorContribution
{
    public int Id { get; set; }

    public int CommReqId { get; set; }

    public int AuthorId { get; set; }

    public string ContributionHtml { get; set; } = null!;

    public DateTime? CreatedDate { get; set; }

    public DateTime? UpdatedDated { get; set; }

    public virtual Author Author { get; set; } = null!;

    public virtual CommunicationRequest CommReq { get; set; } = null!;
}
