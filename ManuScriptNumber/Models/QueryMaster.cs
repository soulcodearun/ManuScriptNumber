using System;
using System.Collections.Generic;

namespace ManuScriptNumber.Models;

public partial class QueryMaster
{
    public string? QuestionText { get; set; }

    public int QuestionId { get; set; }

    public bool? IsActive { get; set; }

    public virtual ICollection<QueryResponse> QueryResponses { get; set; } = new List<QueryResponse>();
}
