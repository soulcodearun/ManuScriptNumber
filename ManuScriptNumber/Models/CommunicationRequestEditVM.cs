using Microsoft.AspNetCore.Mvc.Rendering;

namespace ManuScriptNumber.Models
{
    public class CommunicationRequestEditVM
    {
        public List<SelectListItem> Authors { get; set; }

        // dropdown selected values
        public List<int> SelectedAuthorIds { get; set; } = new();

        // full author + type list (Edit + Submit)
        public List<AuthorTypeVM> AuthorList { get; set; } = new();

        // JSON backup (optional but safe)
        public string AuthorListTypesJson { get; set; }
    }

    public class AuthorTypeVM
    {
        public int AuthorId { get; set; }
        public string AuthorType { get; set; }
    }
}
