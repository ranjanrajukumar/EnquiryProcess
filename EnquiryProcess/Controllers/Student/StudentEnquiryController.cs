using EnquiryProcess.Data;
using Microsoft.AspNetCore.Mvc;
using Microsoft.EntityFrameworkCore;

public class StudentEnquiryController : Controller
{
    private readonly ApplicationDbContext _context;

    public StudentEnquiryController(ApplicationDbContext context)
    {
        _context = context;
    }

    // GET: /StudentEnquiry/Index
    public async Task<IActionResult> Index()
    {
        var list = await _context.StudentEnquiries
                                 .OrderByDescending(x => x.EnquiryId)
                                 .ToListAsync();
        return View(list);
    }

    // GET: /StudentEnquiry/Create
    public IActionResult Create()
    {
        // You can auto-generate EnquiryNo here if you want
        var model = new StudentEnquiry
        {
            EnquiryDate = DateTime.Today
        };
        return View(model);
    }

    // POST: /StudentEnquiry/Create
    [HttpPost]
    [ValidateAntiForgeryToken]
    public async Task<IActionResult> Create(StudentEnquiry model)
    {
        if (!ModelState.IsValid)
            return View(model);

        // (Optional) generate EnquiryNo if empty
        if (string.IsNullOrWhiteSpace(model.EnquiryNo))
        {
            var lastId = await _context.StudentEnquiries
                                       .OrderByDescending(x => x.EnquiryId)
                                       .Select(x => x.EnquiryId)
                                       .FirstOrDefaultAsync();

            model.EnquiryNo = $"ENQ{(lastId + 1):D6}";
        }

        _context.StudentEnquiries.Add(model);
        await _context.SaveChangesAsync();

        TempData["Success"] = "Enquiry saved successfully!";
        return RedirectToAction(nameof(Index));
    }

    // GET: /StudentEnquiry/Edit/5
    public async Task<IActionResult> Edit(int id)
    {
        var data = await _context.StudentEnquiries.FindAsync(id);
        if (data == null) return NotFound();
        return View(data);
    }

    // POST: /StudentEnquiry/Edit/5
    [HttpPost]
    [ValidateAntiForgeryToken]
    public async Task<IActionResult> Edit(int id, StudentEnquiry model)
    {
        if (id != model.EnquiryId) return BadRequest();

        if (!ModelState.IsValid)
            return View(model);

        _context.StudentEnquiries.Update(model);
        await _context.SaveChangesAsync();

        TempData["Success"] = "Enquiry updated!";
        return RedirectToAction(nameof(Index));
    }

    // GET: /StudentEnquiry/Delete/5
    public async Task<IActionResult> Delete(int id)
    {
        var data = await _context.StudentEnquiries.FindAsync(id);
        if (data != null)
        {
            _context.StudentEnquiries.Remove(data);
            await _context.SaveChangesAsync();
        }
        return RedirectToAction(nameof(Index));
    }
}