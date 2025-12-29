using ManuScriptNumber.Models;
using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Mvc;
using Microsoft.EntityFrameworkCore;

namespace ManuScriptNumber.Controllers
{
    public class AuthorController : Controller
    {
        private readonly PublicationContext _context;

        public AuthorController(PublicationContext context)
        {
            _context = context;
        }


        [HttpGet, HttpPost]
        public async Task<IActionResult> Active(int id)
        {
            var Author = await _context.Authors

                .FirstOrDefaultAsync(c => c.AuthorId == id);

            if (Author == null)
                return NotFound();

            // ----------------------------------
            // ✔ 1. Mark as Approved
            // ----------------------------------
            Author.IsActive = true;
           

           

            // Save Manuscript Number
            _context.Update(Author);
            await _context.SaveChangesAsync();
            TempData["SuccessMessage"] = "Author successfully activated.";
            return RedirectToAction(nameof(Index));
        }
        // GET: Authors
        [Authorize]
        [ResponseCache(Duration = 0, Location = ResponseCacheLocation.None, NoStore = true)]
        public async Task<IActionResult> Index(string? search)
        {
            // Start with query (not list)
            var authorsQuery = _context.Authors
                .OrderByDescending(a => a.IsActive)
                .ThenByDescending(a => a.AuthorId)
                .AsQueryable();

            // Apply search filter if provided
            if (!string.IsNullOrWhiteSpace(search))
            {
                search = search.ToLower();

                authorsQuery = authorsQuery.Where(r =>
                    (r.Name != null && r.Name.ToLower().Contains(search)) ||
                    (r.Email != null && r.Email.ToLower().Contains(search)) ||
                    (r.Phone != null && r.Phone.Contains(search)));
            }
            
            // Execute the query after filtering + sorting
            var authors = await authorsQuery.ToListAsync();

            ViewData["CurrentSearch"] = search ?? "";
            return View(authors);
        }

        // GET: Authors/Details/5
        public async Task<IActionResult> Details(int? id)
        {
            if (id == null)
                return NotFound();

            var author = await _context.Authors
                .FirstOrDefaultAsync(m => m.AuthorId == id);

            if (author == null)
                return NotFound();

            return View(author);
        }
       
        //// GET: Authors/Create
        //public IActionResult Create()
        //{
        //    return View();
        //}

        //// POST: Authors/Create
        //[HttpPost]
        //[ValidateAntiForgeryToken]
        //public async Task<IActionResult> Create([Bind("AuthorId,EmpId,IsCdriemployee,Name,Designation,Department,Dob,PermanentAddress,Email,Phone,Affiliation1,Affiliation2,Affiliation3,Country,CreatedDate,IsActive")] Author author)
        //{
        //    if (ModelState.IsValid)
        //    {
        //        author.CreatedDate = DateTime.Now;
        //        author.IsActive = true;
        //        _context.Add(author);
        //        await _context.SaveChangesAsync();
        //        return RedirectToAction(nameof(Index));
        //    }
        //    return View(author);
        //}
        [HttpGet]
        public IActionResult Create()
        {
            return View();
        }

        // -------------------------------
        // CREATE (POST)
        // -------------------------------
        [HttpPost]
        [ValidateAntiForgeryToken]
        [Authorize]
        [ResponseCache(Duration = 0, Location = ResponseCacheLocation.None, NoStore = true)]
        public async Task<IActionResult> Create(Author author)
        {
            if (!ModelState.IsValid)
            {
                return View(author);
            }
            // ✅ Check if email already exists
            bool emailExists = await _context.Authors
                .AnyAsync(a => a.Email == author.Email);

            if (emailExists)
            {
                ModelState.AddModelError("EMail", "Email is already registered.");
                return View(author);
            }
            author.CreatedDate = DateTime.Now;
            author.IsActive = true; // always true on create

            _context.Add(author);
            await _context.SaveChangesAsync();

            TempData["SuccessMessage"] = "New Author added successfully!";
            return RedirectToAction(nameof(Index));
        }

        // GET: Authors/Edit/5
        public async Task<IActionResult> Edit(int? id)
        {
            if (id == null)
                return NotFound();

            var author = await _context.Authors.FindAsync(id);
            if (author == null)
                return NotFound();

            return View(author);
        }

        // POST: Authors/Edit/5
        [HttpPost]
        [ValidateAntiForgeryToken]
        [Authorize]
        [ResponseCache(Duration = 0, Location = ResponseCacheLocation.None, NoStore = true)]
        public async Task<IActionResult> Edit(int id, [Bind("AuthorId,EmpId,IsCdriemployee,Name,Designation,Department,Dob,PermanentAddress,Email,Phone,Affiliation1,Affiliation2,Affiliation3,Country,CreatedDate,IsActive")] Author author)
        {
            if (id != author.AuthorId)
                return NotFound();

            if (ModelState.IsValid)
            {
                try
                {
                    _context.Update(author);
                    await _context.SaveChangesAsync();
                }
                catch (DbUpdateConcurrencyException)
                {
                    if(!_context.Authors.Any(e => e.AuthorId == author.AuthorId))
                        return NotFound();
                    else
                        throw;
                }
                TempData["SuccessMessage"] = "Updated successfully!";

                return RedirectToAction(nameof(Index));
            }
            return View(author);
        }

        // GET: Authors/Delete/5
        public async Task<IActionResult> Delete(int? id)
        {
            if (id == null)
                return NotFound();

            var author = await _context.Authors
                .FirstOrDefaultAsync(m => m.AuthorId == id);
            if (author == null)
                return NotFound();

            return View(author);
        }
        [HttpGet]
        public async Task<IActionResult> CheckEmailExists(string email)
        {
            if (string.IsNullOrEmpty(email))
                return Json(new { exists = false });

            var exists = await _context.Authors.AnyAsync(u => u.Email == email); // adjust entity name

            return Json(new { exists });
        }
        // POST: Authors/Delete/5
        [HttpPost, ActionName("Delete")]
        [ValidateAntiForgeryToken]
        public async Task<IActionResult> DeleteConfirmed(int id)
        {
            var author = await _context.Authors.FindAsync(id);
            if (author != null)
            {
                _context.Authors.Remove(author);
                await _context.SaveChangesAsync();
            }
            TempData["SuccessMessage"] = "Deleted successfully!";
            return RedirectToAction(nameof(Index));
        }
    }
}
