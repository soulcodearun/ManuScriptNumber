using ManuScriptNumber.Helpers;
using ManuScriptNumber.Models;
using Microsoft.AspNetCore.Mvc.Rendering;
using Microsoft.EntityFrameworkCore;
using System.Collections.Generic;
using System.ComponentModel.DataAnnotations;
using System.ComponentModel.DataAnnotations.Schema;
using System.Linq;
namespace ManuScriptNumber.Models
{
    public class ValidateFileAttribute : ValidationAttribute
    {
        public int MaxFileSizeMB { get; set; } = 1; // default 1MB
        public string[] AllowedContentTypes { get; set; } = new[] { "application/pdf", "image/jpeg", "image/png" };

        protected override ValidationResult IsValid(object value, ValidationContext validationContext)
        {
            var file = value as IFormFile;
            if (file != null)
            {
                // Check size
                if (file.Length > MaxFileSizeMB * 1024 * 1024)
                    return new ValidationResult($"File size must not exceed {MaxFileSizeMB} MB.");

                // Check MIME type
                if (!AllowedContentTypes.Contains(file.ContentType))
                    return new ValidationResult("Only PDF, JPG, and PNG files are allowed.");
            }

            return ValidationResult.Success!;
        }
    }
    public class CommunicationRequestViewModel
    {
        public int CommReqId { get; set; }

        [Required(ErrorMessage = "Title is required.")]
        public string? Title { get; set; }
        [Required(ErrorMessage = "Abstract is required.")]
        public string? Abstract { get; set; }
        [Required(ErrorMessage = "Please select Main Author")]
        [Display(Name = "Communicating Authors")]
        public List<string> MainAuthor { get; set; } = new();
        public int? AuthorType { get; set; }
        // Multiple authors
        [Display(Name = "Authors")]
        public List<int> SelectedAuthorIds { get; set; } = new();
        public List<string> SelectedAuthorEmails { get; set; } = new();
        public string? MainAuthorTypesJson { get; set; }
        public string? AuthorListTypesJson { get; set; }
        // ✅ For dropdown binding
        [Display(Name = "Communicating Authors")]
      
        public List<TempAuthorType> AuthorList { get; set; } = new();
        public List<TempAuthorType> CommunicatingAuthor { get; set; } = new();
        //public List<AuthorContributionViewModel> AuthorContributions { get; set; } = new();
        public List<AuthorContribution> AuthorContributions { get; set; }
        = new();
        //public List<AuthorContribution> AuthorContributions { get; set; } = new List<AuthorContribution>();
        [Required(ErrorMessage = "Please select the SciAuditor.")]
        [UniqueSciAuditorValidation("MainAuthor", "Authors", "SelectedAuthorIds", ErrorMessage = "SciAuditor must be unique.")]
        public string? SciAuditor { get; set; }
        public List<SelectListItem> Authors { get; set; } = new();
        [Required]
        public int? JournalId { get; set; }
        public string? JournalName { get; set; }
        public string? JournalType { get; set; }
        public string? TypeOfPaper { get; set; }
        public List<Journal>? Journals { get; set; }
        //public DbSet<AuthorContribution>? AuthorContributions { get; set; }
        // Questions
        public string? ManuScriptNumber { get; set; }
        [DataType(DataType.Upload)]
        public string? ManuScriptAttachment { get; set; }
        [NotMapped] // Don’t store file directly in DB
        public IFormFile? ManuScriptFile { get; set; }
        public bool? IsApproved { get; set; }
        public int? CreatedBy { get; set; }
        public DateTime? CreatedDate { get; set; }
        public DateTime? ApprovedDate { get; set; }
        public List<SelectListItem> ScientificAuditors { get; set; } = new();
        public List<QueryAnswerViewModel> QuestionAnswers { get; set; } = new();
    }
    public class TempAuthorType
    {
        public int authorId { get; set; }
        public string? authorName { get; set; }
        public string? authorType { get; set; }
    }
    public class QueryAnswerViewModel
    {
        public int QuestionId { get; set; }
        public string QuestionText { get; set; } = string.Empty;
        [Required(ErrorMessage = "Please select Yes or No.")]
        public string? Answer { get; set; }

        [DataType(DataType.Upload)]
        public string? Attachment { get; set; }

        [ValidateFile(MaxFileSizeMB = 1, AllowedContentTypes = new[] { "application/pdf", "image/jpeg", "image/png" })]
        public IFormFile? AttachmentFile { get; set; }
    }
    public class AuthorContributionVM
    {
        public int Id { get; set; }

        [Required]
        public int AuthorId { get; set; }

        public string? ContributionHtml { get; set; }
    }

}
