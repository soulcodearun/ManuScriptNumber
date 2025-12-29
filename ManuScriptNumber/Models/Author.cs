using System;
using System.Collections.Generic;

namespace ManuScriptNumber.Models;

public partial class Author
{
    public int AuthorId { get; set; }

    public string? EmpId { get; set; }

    public bool IsCdriemployee { get; set; }

    public string? Name { get; set; }

    public int? Designation { get; set; }

    public int? Department { get; set; }

    public DateOnly? Dob { get; set; }

    public string? PermanentAddress { get; set; }

    public string? Email { get; set; }

    public string? Phone { get; set; }

    public string? Affiliation1 { get; set; }

    public string? Affiliation2 { get; set; }

    public string? Affiliation3 { get; set; }

    public string? Country { get; set; }

    public DateTime? CreatedDate { get; set; }

    public bool? IsActive { get; set; }

    public DateTime? UpdatedDate { get; set; }

    public virtual ICollection<AuthorContribution> AuthorContributions { get; set; } = new List<AuthorContribution>();

    public virtual ICollection<AuthorList> AuthorLists { get; set; } = new List<AuthorList>();

    public virtual ICollection<CommunicatingAuthor> CommunicatingAuthors { get; set; } = new List<CommunicatingAuthor>();
}
