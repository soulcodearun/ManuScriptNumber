namespace ManuScriptNumber.Models
{
    public class AuthorContributionViewModel
    {
        public int Id { get; set; }          // ContributionId
        public int AuthorId { get; set; }
        public string? ContributionHtml { get; set; }
    }
}
