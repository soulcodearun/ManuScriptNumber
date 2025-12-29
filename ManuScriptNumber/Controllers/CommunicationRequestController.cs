
using ManuScriptNumber.Models;
using ManuScriptNumber.Services;
using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Mvc;
using Microsoft.AspNetCore.Mvc.Rendering;
using Microsoft.EntityFrameworkCore;
using Newtonsoft.Json;
using Org.BouncyCastle.Ocsp;
using System.Text.RegularExpressions;
namespace ManuScriptNumber.Controllers
{
    public class CommunicationRequestController : Controller
    {
       
        private readonly PublicationContext _context;
        private readonly IWebHostEnvironment _env;
        private readonly IWebHostEnvironment _hostingEnvironment;
        private readonly IEmailService _emailService;
        public CommunicationRequestController(PublicationContext context, IWebHostEnvironment env, IWebHostEnvironment hostingEnvironment,IEmailService emailService)
        {
            
            _context = context;
            _env = env;
            _emailService = emailService;
            _hostingEnvironment = hostingEnvironment;
        }
        public string GetAuthorCode(string fullName)
        {
            if (string.IsNullOrWhiteSpace(fullName))
                return "";

            var parts = fullName.Trim().Split(' ', StringSplitOptions.RemoveEmptyEntries);

            if (parts.Length == 1)
            {
                // only one name → A_A
                var letter = parts[0][0].ToString().ToUpper();
                return $"{letter}_{letter}";
            }

            var first = parts[0][0].ToString().ToUpper();
            var last = parts[parts.Length - 1][0].ToString().ToUpper();

            return $"{first}_{last}";
        }
       
        public string GetCombinedAuthorCode(List<string> authorNames)
        {
            var codes = new List<string>();

            foreach (var name in authorNames)
            {
                codes.Add(GetAuthorCode(name));    // A_K, P_Y, etc.
            }

            // Remove underscore inside individual codes for final number
            var finalCodes = codes.Select(c => c.Replace("_", "")).ToList();

            return string.Join("_", finalCodes);   // AK_PY
        }
        public string GenerateManuscriptNumber(List<string> authors, int sequence)
        {
            var year = DateTime.Now.Year;
            var authorCode = GetCombinedAuthorCode(authors); // AK_PY

            return $"{year}_{authorCode}_{sequence}";
        }

        [HttpGet, HttpPost]
        public async Task<IActionResult> Approve(int id)
        {
            var commReq = await _context.CommunicationRequests
                .Include(c => c.CommunicatingAuthors)
                    .ThenInclude(ca => ca.Author)
                .FirstOrDefaultAsync(c => c.CommReqId == id);

            if (commReq == null)
                return NotFound();

            int year = DateTime.Now.Year;

            var manuscriptNumbers = await _context.CommunicationRequests
                .Where(c => c.ManuScriptNumber != null &&
                            c.ManuScriptNumber.StartsWith(year.ToString()))
                .Select(c => c.ManuScriptNumber)
                .ToListAsync();

            int lastSequence = manuscriptNumbers
                .Select(m => int.Parse(m.Split('_').Last()))
                .DefaultIfEmpty(0)
                .Max();

            int sequence = lastSequence + 1;

            commReq.IsApproved = true;
            commReq.ApprovedDate = DateTime.Now;

            var authorNames = commReq.CommunicatingAuthors
                .Select(ca => ca.Author.Name)
                .ToList();

            commReq.ManuScriptNumber =
                $"{year}_{GetCombinedAuthorCode(authorNames)}_{sequence}";

            _context.Update(commReq);
            await _context.SaveChangesAsync();

            TempData["Success"] = "Request approved successfully.";
            return RedirectToAction("Details", new { id });
        }




        private async Task SendApprovalEmailAsync(List<string> recipientEmails, CommunicationRequest commReq)
        {
            var message = new MimeKit.MimeMessage();
            message.From.Add(new MimeKit.MailboxAddress("CDRI Publication System", "no-reply@cdri.res.in"));

            // Add recipients
            foreach (var email in recipientEmails)
            {
                message.To.Add(new MimeKit.MailboxAddress("", "arunkumar627281@gmail.com"));
            }

            // Clean title from HTML tags
            string cleanTitle = Regex.Replace(commReq.Title ?? "", "<.*?>", string.Empty);

            // Subject MUST be plain text
            message.Subject = $"Manuscript Approved – {cleanTitle}";

            message.Body = new MimeKit.BodyBuilder
            {
                HtmlBody = $@"
            <p>Dear Author,</p>
            <p>Your communication request titled <strong>{commReq.Title}</strong> has been approved.</p>
            <h1><strong>Manuscript Number:</strong> {commReq.ManuScriptNumber}</h1>
            <h><strong>Approved Date:</strong> {DateTime.Now:dd-MMM-yyyy}</h>
            <p>Please proceed with further steps as per guideline.</p>
            <br/>
            <p>Regards,<br/>CDRI Publication Team</p>"
            }.ToMessageBody();

            using (var client = new MailKit.Net.Smtp.SmtpClient())
            {
                await client.ConnectAsync("smtp.gmail.com", 587, MailKit.Security.SecureSocketOptions.StartTls);

                await client.AuthenticateAsync("arunkumar627281@gmail.com", "aqyw qjlt lrxi pclw");

                await client.SendAsync(message);
                await client.DisconnectAsync(true);
            }

        }


        [HttpGet]
        public async Task<IActionResult> GetAuthorsEmails(string ids)
        {
            if (string.IsNullOrEmpty(ids))
                return Json(new List<object>());

            var idList = ids.Split(',').Select(int.Parse).ToList();

            var authors = await _context.Authors
                .Where(a => a.IsActive == true)
                .Where(a => idList.Contains(a.AuthorId))
                .Select(a => new
                {
                    id = a.AuthorId,  // ✅ Include ID
                    name = a.Name,
                    email = a.Email
                })
                .ToListAsync();

            return Json(authors);
        }
        public IActionResult GetAuthorsInfo(string ids)
        {
            var authorIds = ids.Split(',').Select(int.Parse).ToList();
            var authors = _context.Authors
                .Where(a => a.IsActive == true)
                .Where(a => authorIds.Contains(a.AuthorId))
                .Select(a => new { a.AuthorId, a.IsCdriemployee })  // Ensure 'IsCdriemployee' is returned
                .ToList();

            return Json(authors);
        }




        // GET Journal Details (for auto-fill)
        [HttpGet]
        public async Task<IActionResult> GetJournalDetails(int id)
        {
            var journal = await _context.Journals
                .Where(j => j.JournalId == id)
                .Select(j => new
                {
                    journalName = j.JournalName,
                    journalType = j.JournalType,
                    typeOfPaper = j.TypeOfPaper
                })
                .FirstOrDefaultAsync();

            if (journal == null)
                return NotFound();

            return Json(journal);
        }


        // GET: CommunicationRequest/Details/5
        [ResponseCache(Duration = 0, Location = ResponseCacheLocation.None, NoStore = true)]
        [Authorize]
        public async Task<IActionResult> Details(int id)
        {
            // Include Journal and AuthorContributions with Author
            var commReq = await _context.CommunicationRequests
                .Include(c => c.Journal)
                .Include(c => c.AuthorContributions)
                    .ThenInclude(ac => ac.Author)
                        .Include(c => c.CommunicatingAuthors)
                        .Include(c => c.AuthorLists)
                .FirstOrDefaultAsync(c => c.CommReqId == id);

            if (commReq == null)
                return NotFound();

            // Get all authors
            var authors = await _context.Authors
    .Select(a => new Author
    {
        AuthorId = a.AuthorId,
        Name = a.Name ?? "Unknown",
        Email = a.Email ?? "N/A"
    })
    .ToListAsync();
            var authorLookup = authors.ToDictionary(a => a.AuthorId, a => a.Name);
            // Communicating (Main) Authors
            var communicatingAuthors = commReq.CommunicatingAuthors
        .Select(c => new TempAuthorType
        {
            authorId = c.AuthorId ?? 0,
            authorName = authorLookup.TryGetValue(c.AuthorId ?? 0, out var name)
                ? name
                : "Unknown",
            authorType = c.AuthorType
        })
        .ToList();

            var authorList = commReq.AuthorLists
                .Select(c => new TempAuthorType
                {
                    authorId = c.AuthorId ?? 0,
                    authorName = authorLookup.TryGetValue(c.AuthorId ?? 0, out var name)
                        ? name
                        : "Unknown",
                    authorType = c.AuthorType
                })
                .ToList();
            

            List<int> sciAuditorIds = string.IsNullOrEmpty(commReq.SciAuditor)
                ? new List<int>()
                : commReq.SciAuditor.Split(',')
                    .Select(x => int.TryParse(x, out var val) ? val : 0)
                    .Where(x => x > 0)
                    .ToList();

            // Get SciAuditor details (Name + Email)
            var sciAuditors = await _context.Authors
                .Where(a => sciAuditorIds.Contains(a.AuthorId))
                .Select(a => a.Name + " (" + a.Email + ")")
                .ToListAsync();
            // Get question responses
            var responses = await _context.QueryResponses
                .Where(r => r.CommReqId == id)
                .ToListAsync();
            

            var questions = await _context.QueryMasters.ToListAsync();
            
            var vm = new CommunicationRequestViewModel
            {
                CommReqId = commReq.CommReqId,
                Title = commReq.Title,
                Abstract = commReq.Abstract,
                //MainAuthor = commReq.MainAuthor,
                JournalName = commReq.Journal?.JournalName,
                JournalType = commReq.JournalType,
                TypeOfPaper = commReq.TypeOfPaper,
                SciAuditor = string.Join(", ", sciAuditors), // 👈 formatted with names and emails
                CommunicatingAuthor = communicatingAuthors,
                AuthorList = authorList,
                ManuScriptNumber=commReq.ManuScriptNumber,
                IsApproved = commReq.IsApproved,
                ManuScriptAttachment = commReq.ManuScriptAttachment,
                AuthorContributions=commReq.AuthorContributions.ToList(),

                QuestionAnswers = (from q in questions
                                   join r in responses on q.QuestionId equals r.QuestionId into qr
                                   from r in qr.DefaultIfEmpty()
                                   select new QueryAnswerViewModel
                                   {
                                       QuestionId = q.QuestionId,
                                       QuestionText = q.QuestionText,
                                       Answer = r?.Answer,
                                       Attachment = r?.Attachment
                                   }).ToList(),
                //Authors = selectedAuthorNames.Select(n => new SelectListItem { Text = n, Value = n }).ToList()
            };

            return View(vm);
        }

        // GET: CommunicationRequest/Create
        [ResponseCache(Duration = 0, Location = ResponseCacheLocation.None, NoStore = true)]
        [Authorize]
        public async Task<IActionResult> Create()
        {
            var questions = await _context.QueryMasters
                .Where(q => q.IsActive == true)
                .ToListAsync();

            var vm = new CommunicationRequestViewModel
            {
                //Authors = await _context.Authors.Where(a => a.IsActive == true).Select(a => new SelectListItem
                //{
                //    Value = a.AuthorId.ToString(),
                //    Text = a.Name   // 👈 Only name in dropdown
                //}).ToListAsync(),
                Authors = _context.Authors
                .Where(a => a.IsActive == true)
                .Select(a => new SelectListItem
                {
                    Value = a.AuthorId.ToString(),
                    Text = $"{a.Name ?? "(No name)"} ({a.Email ?? "(No email)"})"
                })
                .ToList(),
                Journals = await _context.Journals.ToListAsync(),

                QuestionAnswers = questions.Select(q => new QueryAnswerViewModel
                {
                    QuestionId = q.QuestionId,
                    QuestionText = q.QuestionText
                }).ToList()
            };

            return View(vm);
        }


        [HttpPost]
        [ValidateAntiForgeryToken]
        [ResponseCache(Duration = 0, Location = ResponseCacheLocation.None, NoStore = true)]
        [Authorize]
        public async Task<IActionResult> Create(Dictionary<int, string> ContributionHtml, string MainAuthorTypesJson, string AuthorListTypesJson, CommunicationRequestViewModel model)
        {
            if (!ModelState.IsValid)
            {
                // Repopulate dropdowns and questions if validation fails
                model.Authors = await _context.Authors
                    .Where(a => a.IsActive == true)
                    .Where(a => a.IsActive == true)
                    .Select(a => new SelectListItem
                    {
                        Value = a.AuthorId.ToString(),
                        Text = a.Name ?? "(No name)" + " (" + a.Email ?? "(No email)" + ")"
                    }).ToListAsync();

                model.Journals = await _context.Journals.ToListAsync();

                var questions = await _context.QueryMasters
                    .Where(q => q.IsActive == true)
                    .ToListAsync();

                model.QuestionAnswers = questions.Select(q => new QueryAnswerViewModel
                {
                    QuestionId = q.QuestionId,
                    QuestionText = q.QuestionText
                }).ToList();

                return View(model);
            }

            // ✅ 1️⃣ Handle Manuscript File Upload First
            string? manuscriptPath = null;
            if (model.ManuScriptFile != null)
            {
                var file = model.ManuScriptFile;
                var extension = Path.GetExtension(file.FileName).ToLowerInvariant();

                if (extension != ".pdf")
                {
                    ModelState.AddModelError("ManuScriptFile", "Only PDF files are allowed.");
                }

                if (file.Length > 1 * 1024 * 1024)
                {
                    ModelState.AddModelError("ManuScriptFile", "File size must not exceed 1 MB.");
                }

                if (!ModelState.IsValid)
                    return View(model);

                // Save file
                var uploadsFolder = Path.Combine(Directory.GetCurrentDirectory(), "wwwroot", "ManuScriptFiles");
                if (!Directory.Exists(uploadsFolder))
                    Directory.CreateDirectory(uploadsFolder);

                var uniqueFileName = Guid.NewGuid() + "_" + file.FileName;
                var filePath = Path.Combine(uploadsFolder, uniqueFileName);

                using (var stream = new FileStream(filePath, FileMode.Create))
                {
                    await file.CopyToAsync(stream);
                }

                manuscriptPath = "/ManuScriptFiles/" + uniqueFileName;
            }
            else
            {
                ModelState.AddModelError("ManuScriptFile", "Please upload a PDF file.");
                return View(model);
            }
            var loginUserName = User?.Identity?.Name;

            var loginUser = await _context.Users
                .FirstOrDefaultAsync(u => u.UserId == loginUserName);

            if (loginUser == null)
            {
                return Unauthorized();
            }

            int createdById = loginUser.Id;
            // ✅ 2️⃣ Save CommunicationRequest Entity
            var commReq = new CommunicationRequest
            {
                Title = model.Title = Regex.Replace(model.Title ?? "", "<>", ""),
                Abstract = model.Abstract = Regex.Replace(model.Abstract ?? "", "<>", ""),
                //MainAuthor = model.MainAuthor != null ? string.Join(",", model.MainAuthor) : null,
                SciAuditor = model.SciAuditor,
                //AuthorId = model.SelectedAuthorIds != null ? string.Join(",", model.SelectedAuthorIds) : null,
                JournalId = model.JournalId,
                JournalType = model.JournalType,
                TypeOfPaper = model.TypeOfPaper,
                CreatedBy = createdById,
                IsApproved = false,
                IsActive=true,
                ManuScriptAttachment = manuscriptPath,
                CreatedDate = DateTime.Now
            };

            _context.CommunicationRequests.Add(commReq);
            await _context.SaveChangesAsync();

            // Save Selected Authors (AuthorList table)
            var mainAuthorTypes = JsonConvert.DeserializeObject<List<TempAuthorType>>(model.MainAuthorTypesJson);
            var authorListTypes = JsonConvert.DeserializeObject<List<TempAuthorType>>(model.AuthorListTypesJson);

            // Save Communicating Authors
            foreach (var m in mainAuthorTypes)
            {
                _context.CommunicatingAuthors.Add(new CommunicatingAuthor
                {
                    AuthorId = m.authorId,
                    CommReqId = commReq.CommReqId,
                    AuthorType = m.authorType
                });
            }

            // Save Normal Author List
            foreach (var a in authorListTypes)
            {
                _context.AuthorLists.Add(new AuthorList
                {
                    AuthorId = a.authorId,
                    CommReqId = commReq.CommReqId,
                    AuthorType = a.authorType
                });
            }

            _context.SaveChanges();


            // ✅ 3️⃣ Save Author Contributions
            // Save Author Contributions based on AuthorId key
            if (ContributionHtml != null)
            {
                foreach (var entry in ContributionHtml)
                {
                    int authorId = entry.Key;
                    string contribution = Regex.Replace(entry.Value ?? "", "<>", "");

                    _context.AuthorContributions.Add(new AuthorContribution
                    {
                        CommReqId = commReq.CommReqId,
                        AuthorId = authorId,
                        ContributionHtml = contribution
                    });
                }

                await _context.SaveChangesAsync();
            }


            // ✅ 4️⃣ Save Question Responses
            if (model.QuestionAnswers != null && model.QuestionAnswers.Count > 0)
            {
                foreach (var qa in model.QuestionAnswers)
                {
                    string? filePath = null;

                    if (qa.AttachmentFile != null && qa.AttachmentFile.Length > 0)
                    {
                        if (qa.AttachmentFile.Length > 1048576)
                        {
                            ModelState.AddModelError("", "File size must not exceed 1MB.");
                            return View(model);
                        }

                        var allowedExt = new[] { ".pdf", ".jpg", ".jpeg", ".png" };
                        var ext = Path.GetExtension(qa.AttachmentFile.FileName).ToLower();

                        if (!allowedExt.Contains(ext))
                        {
                            ModelState.AddModelError("", "Invalid file type. Only PDF, JPG, JPEG, PNG allowed.");
                            return View(model);
                        }

                        string uploadsFolder = Path.Combine(_env.WebRootPath, "uploads");
                        if (!Directory.Exists(uploadsFolder))
                            Directory.CreateDirectory(uploadsFolder);

                        string uniqueFileName = Guid.NewGuid() + ext;
                        string fullPath = Path.Combine(uploadsFolder, uniqueFileName);

                        using (var stream = new FileStream(fullPath, FileMode.Create))
                        {
                            await qa.AttachmentFile.CopyToAsync(stream);
                        }

                        filePath = "/uploads/" + uniqueFileName;
                    }

                    var response = new QueryResponse
                    {
                        QuestionId = qa.QuestionId,
                        CommReqId = commReq.CommReqId,
                        Answer = qa.Answer,
                        Attachment = filePath
                    };

                    _context.QueryResponses.Add(response);
                }

                await _context.SaveChangesAsync();
            }
            TempData["Success"] = "Submited Successfully.";

            // ✅ 5️⃣ Redirect to Details Page
            return RedirectToAction("Details", new { id = commReq.CommReqId });
        }

        // ============================================================
        // GET: CommunicationRequest/Edit/5
        // ============================================================
        [HttpGet]
        public async Task<IActionResult> Edit(int id)
        {
              
            var request = await _context.CommunicationRequests
                .Include(r => r.AuthorContributions)
                .ThenInclude(ac => ac.Author)
                .Include(r=>r.AuthorLists)
                .Include(r => r.CommunicatingAuthors)
                .Include(r => r.QueryResponses)
                .ThenInclude(q => q.Question)
                .FirstOrDefaultAsync(r => r.CommReqId == id);

            if (request == null)
                return NotFound();

            var authors = await _context.Authors
                .Select(a => new SelectListItem
                {
                    Value = a.AuthorId.ToString(),
                    Text = $"{a.Name ?? "(name)"} ({a.Email ?? "(Email)"})"
                }).ToListAsync();
            var AuthorLists = request.AuthorLists
            .Where(a => a.AuthorId.HasValue)
            .Select(a => new TempAuthorType
            {
                authorId = a.AuthorId.Value,
                authorType = a.AuthorType
            }).ToList();
            

            var CommunicatingAuthor = request.CommunicatingAuthors
              .Where(a => a.AuthorId.HasValue)
              .Select(a => new TempAuthorType
              {
                  authorId = a.AuthorId.Value,
                  authorType = a.AuthorType
              }).ToList();
            var journals = await _context.Journals.ToListAsync();
           

            var viewModel = new CommunicationRequestViewModel
            {
                CommReqId = request.CommReqId,
                Title = request.Title,
                Abstract = request.Abstract,
                JournalId = request.JournalId,
                JournalType = request.JournalType,
                TypeOfPaper = request.TypeOfPaper,
                SciAuditor = request.SciAuditor,
                ManuScriptAttachment = request.ManuScriptAttachment,
                Authors = authors,
                Journals = journals,
                // ✅ REQUIRED FOR DROPDOWNS
                SelectedAuthorIds = AuthorLists.Select(a => a.authorId).ToList(),
                MainAuthor = CommunicatingAuthor.Select(a => a.authorId.ToString()).ToList(),

                // ✅ YOUR EXISTING DATA
                AuthorList = AuthorLists,
                CommunicatingAuthor = CommunicatingAuthor,
                AuthorContributions = request.AuthorContributions.ToList(),

                QuestionAnswers = request.QueryResponses.Select(q => new QueryAnswerViewModel
                {
                    QuestionId = q.QuestionId,
                    QuestionText = q.Question?.QuestionText ?? "",
                    Answer = q.Answer,
                    Attachment = q.Attachment
                }).ToList()
            };

            return View(viewModel);
        }
        private async Task PopulateEditViewModel(CommunicationRequestViewModel model,CommunicationRequest request)
        {
            model.Authors = await _context.Authors
                .Select(a => new SelectListItem
                {
                    Value = a.AuthorId.ToString(),
                    Text = $"{a.Name ?? "(name)"} ({a.Email ?? "(Email)"})"
                }).ToListAsync();

            model.Journals = await _context.Journals.ToListAsync();

            model.SelectedAuthorIds = request.AuthorLists
                .Where(a => a.AuthorId.HasValue)
                .Select(a => a.AuthorId.Value)
                .ToList();

            model.MainAuthor = request.CommunicatingAuthors
                .Where(a => a.AuthorId.HasValue)
                .Select(a => a.AuthorId.Value.ToString())
                .ToList();

            model.AuthorList = request.AuthorLists
                .Where(a => a.AuthorId.HasValue)
                .Select(a => new TempAuthorType
                {
                    authorId = a.AuthorId.Value,
                    authorType = a.AuthorType
                }).ToList();
            var authors = await _context.Authors
                .Select(a => new SelectListItem
                {
                    Value = a.AuthorId.ToString(),
                    Text = $"{a.Name ?? "(name)"} ({a.Email ?? "(Email)"})"
                }).ToListAsync();
            model.Authors = authors;
            model.CommunicatingAuthor = request.CommunicatingAuthors
                .Where(a => a.AuthorId.HasValue)
                .Select(a => new TempAuthorType
                {
                    authorId = a.AuthorId.Value,
                    authorType = a.AuthorType
                }).ToList();
            model.AuthorContributions = model.AuthorContributions.ToList();

            model.QuestionAnswers = request.QueryResponses
                .Select(q => new QueryAnswerViewModel
                {
                    QuestionId = q.QuestionId,
                    QuestionText = q.Question?.QuestionText ?? "",
                    Answer = q.Answer,
                    Attachment = q.Attachment
                }).ToList();
        }

        // ============================================================
        // POST: CommunicationRequest/Edit
        // ============================================================
        [HttpPost]
        [ValidateAntiForgeryToken]
        public async Task<IActionResult> Edit(CommunicationRequestViewModel model,string? AuthorListTypesJson,string? MainAuthorTypesJson)
        {
            if (!ModelState.IsValid)
            {
                var req = await _context.CommunicationRequests
                    .Include(r => r.AuthorLists)
                    .Include(r => r.CommunicatingAuthors)
                    .Include(r => r.AuthorContributions)
                    .Include(r => r.QueryResponses)
                    .ThenInclude(q => q.Question)
                    .FirstOrDefaultAsync(r => r.CommReqId == model.CommReqId);

                if (req == null)
                    return NotFound();

                await PopulateEditViewModel(model, req);

                return View(model);   // ✅ Everything stays visible
            }


            var request = await _context.CommunicationRequests
                .Include(r => r.AuthorLists)
                .Include(r => r.CommunicatingAuthors)
                .Include(r => r.AuthorContributions)
                .Include(r => r.QueryResponses)
                .FirstOrDefaultAsync(r => r.CommReqId == model.CommReqId);

            if (request == null)
                return NotFound();

            // ============================================================
            // BASIC FIELDS
            // ============================================================
            request.Title = model.Title;
            request.Abstract = model.Abstract;
            request.JournalId = model.JournalId;
           
            request.JournalType = model.JournalType;
            request.TypeOfPaper = model.TypeOfPaper;
            request.SciAuditor = model.SciAuditor;
            request.CreatedDate = DateTime.Now;

            // ============================================================
            // MANUSCRIPT FILE (optional replace)
            // ============================================================
            if (model.ManuScriptFile != null)
            {
                var uploads = Path.Combine(Directory.GetCurrentDirectory(), "wwwroot/uploads");
                Directory.CreateDirectory(uploads);

                var fileName = $"{Guid.NewGuid()}_{model.ManuScriptFile.FileName}";
                var filePath = Path.Combine(uploads, fileName);

                using (var stream = new FileStream(filePath, FileMode.Create))
                {
                    await model.ManuScriptFile.CopyToAsync(stream);
                }

                request.ManuScriptAttachment = "/uploads/" + fileName;
            }

            // ============================================================
            // AUTHORS (JSON → DB)
            // ============================================================
            var authorListTypes = string.IsNullOrEmpty(AuthorListTypesJson)
                ? new List<TempAuthorType>()
                : System.Text.Json.JsonSerializer.Deserialize<List<TempAuthorType>>(AuthorListTypesJson);

            var mainAuthorTypes = string.IsNullOrEmpty(MainAuthorTypesJson)
                ? new List<TempAuthorType>()
                : System.Text.Json.JsonSerializer.Deserialize<List<TempAuthorType>>(MainAuthorTypesJson);

            // Clear existing
            _context.AuthorLists.RemoveRange(request.AuthorLists);
            _context.CommunicatingAuthors.RemoveRange(request.CommunicatingAuthors);

            // Save Author List
            foreach (var a in authorListTypes!)
            {
                request.AuthorLists.Add(new AuthorList
                {
                    CommReqId = request.CommReqId,
                    AuthorId = a.authorId,
                    AuthorType = a.authorType
                });
            }

            // Save Communicating Authors
            foreach (var a in mainAuthorTypes!)
            {
                request.CommunicatingAuthors.Add(new CommunicatingAuthor
                {
                    CommReqId = request.CommReqId,
                    AuthorId = a.authorId,
                    AuthorType = a.authorType
                });
            }

            // ============================================================
            // AUTHOR CONTRIBUTIONS
            // ============================================================
            _context.AuthorContributions.RemoveRange(request.AuthorContributions);

            foreach (var c in model.AuthorContributions)
            {
                request.AuthorContributions.Add(new AuthorContribution
                {
                    CommReqId = request.CommReqId,
                    AuthorId = c.AuthorId,
                    ContributionHtml = c.ContributionHtml
                });
            }

            // ============================================================
            // QUESTIONS & ANSWERS
            // ============================================================
            foreach (var q in model.QuestionAnswers)
            {
                var dbQ = request.QueryResponses.FirstOrDefault(x => x.QuestionId == q.QuestionId);
                if (dbQ == null) continue;

                dbQ.Answer = q.Answer;

                if (q.AttachmentFile != null)
                {
                    var uploads = Path.Combine(Directory.GetCurrentDirectory(), "wwwroot/uploads");
                    Directory.CreateDirectory(uploads);

                    var fileName = $"{Guid.NewGuid()}_{q.AttachmentFile.FileName}";
                    var filePath = Path.Combine(uploads, fileName);

                    using (var stream = new FileStream(filePath, FileMode.Create))
                    {
                        await q.AttachmentFile.CopyToAsync(stream);
                    }

                    dbQ.Attachment = "/uploads/" + fileName;
                }
            }

            // ============================================================
            // SAVE
            // ============================================================
            await _context.SaveChangesAsync();

            TempData["Success"] = "Communication Request updated successfully!";
            return RedirectToAction(nameof(Edit), new { id = request.CommReqId });
        }



        // =============================
        // INDEX
        // =============================
        [HttpGet]
        public async Task<IActionResult> Index(string? search)
        {
            // Base query including related Journal info
            var requests = _context.CommunicationRequests
                .Include(r => r.Journal)
                .Include(r=>r.CommunicatingAuthors)
                .ThenInclude(ca => ca.Author)
                .AsQueryable();

            var authors = await _context.Authors
            .Select(a => new Author
                {
                AuthorId = a.AuthorId,
                Name = a.Name ?? "Unknown",
                Email = a.Email ?? "N/A"
                })
    .ToListAsync();
            // ✅ Always build dictionary (for the view)
            ViewBag.AuthorLookup = authors.ToDictionary(a => a.AuthorId, a => a.Name ?? "(No name)");
            // Apply search filter if provided
            if (!string.IsNullOrWhiteSpace(search))
            {
                search = search.ToLower();

                requests = requests.Where(r =>
                    (r.ManuScriptNumber != null && r.ManuScriptNumber.ToLower().Contains(search)) ||
                    (r.Title != null && r.Title.ToLower().Contains(search)) ||
                    (r.CommunicatingAuthors != null &&r.CommunicatingAuthors.Any(ca =>ca.Author != null &&
                    ca.Author.Name != null &&ca.Author.Name.ToLower().Contains(search))) ||
                    (r.Journal != null && r.Journal.JournalName.ToLower().Contains(search)) ||
                    (r.TypeOfPaper != null && r.TypeOfPaper.ToLower().Contains(search)) ||
                    (r.SciAuditor != null && r.SciAuditor.ToLower().Contains(search)));
            }

            // Send search text back to view so it stays in the search box
            ViewData["CurrentSearch"] = search ?? "";

            var list = await requests.OrderByDescending(r => r.CommReqId).ToListAsync();
            return View(list);
        }
    }
}
