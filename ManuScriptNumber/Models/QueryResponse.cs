using System;
using System.Collections.Generic;

namespace ManuScriptNumber.Models;

public partial class QueryResponse
{
    public int AnsId { get; set; }

    public int QuestionId { get; set; }

    public int CommReqId { get; set; }

    public string? Answer { get; set; }

    public string? Attachment { get; set; }

    public DateTime? CreatedDate { get; set; }

    public DateTime? UpdatedDate { get; set; }

    public virtual CommunicationRequest CommReq { get; set; } = null!;

    public virtual QueryMaster Question { get; set; } = null!;
}
