using System;
using System.Collections.Generic;

namespace ManuScriptNumber.Models;

public partial class CommunicatingAuthor
{
    public int Id { get; set; }

    public int? AuthorId { get; set; }

    public int? CommReqId { get; set; }

    public string? AuthorType { get; set; }

    public DateTime? CreatedDate { get; set; }

    public DateTime? UpdatedDate { get; set; }

    public virtual Author? Author { get; set; }

    public virtual CommunicationRequest? CommReq { get; set; }
}
