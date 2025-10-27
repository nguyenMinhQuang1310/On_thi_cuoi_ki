using System;
using System.Collections.Generic;
using System.Linq;
using System.Threading.Tasks;
using Microsoft.AspNetCore.Mvc;
using Microsoft.AspNetCore.Mvc.Rendering;
using Microsoft.EntityFrameworkCore;
using On_thi_cuoi_ki.Data;
using On_thi_cuoi_ki.Models;
using X.PagedList.Extensions;

namespace On_thi_cuoi_ki.Controllers
{
    public class BandController : Controller
    {
        private readonly On_thi_cuoi_kiContext _context;

        public BandController(On_thi_cuoi_kiContext context)
        {
            _context = context;
        }

        // GET: Band
        public async Task<IActionResult> Index(string? searchString, string? sortBy, string? sortDir, int pageNumber = 1, int pageSize = 3)
        {   
            var query = from b in _context.Band
                        join g in _context.Genre on b.GenreId equals g.GenreID
                        select new BandGenreViewModel
                        {
                            BandId = b.BandId,
                            Name = b.Name,
                            FormedYear = b.FormedYear,
                            Members = b.Members,
                            GenreName = g.Name,
                            Characteristics = g.Characteristics
                        };

            if (!string.IsNullOrWhiteSpace(searchString))
            {
                var ss = searchString.Trim();

                bool hasName = !string.IsNullOrEmpty(ss);
                bool hasFormedYear = int.TryParse(ss, out var formedYearVal);
                bool hasMembers = int.TryParse(ss, out var membersVal);
                bool hasGenreName = !string.IsNullOrEmpty(ss);
                bool hasCharacteristics = !string.IsNullOrEmpty(ss);

                query = query.Where(x =>
                    EF.Functions.Like(x.Name, $"%{ss}%") ||
                    (hasFormedYear && x.FormedYear == formedYearVal) ||
                    (hasMembers && x.Members == membersVal) ||
                    EF.Functions.Like(x.GenreName, $"%{ss}%") ||
                    EF.Functions.Like(x.Characteristics, $"%{ss}%")
                );
            }

            sortBy = (sortBy ?? "Name").Trim();
            sortDir = (sortDir ?? "asc").Trim().ToLower();

            query = (sortBy, sortDir) switch
            {
                ("Name", "desc") => query.OrderByDescending(x => x.Name).ThenBy(x => x.BandId),
                ("Name", _) => query.OrderBy(x => x.Name).ThenBy(x => x.BandId),

                ("FormedYear", "desc") => query.OrderByDescending(x => x.FormedYear).ThenBy(x => x.BandId),
                ("FormedYear", _) => query.OrderBy(x => x.FormedYear).ThenBy(x => x.BandId),

                ("Members", "desc") => query.OrderByDescending(x => x.Members).ThenBy(x => x.BandId),
                ("Members", _) => query.OrderBy(x => x.Members).ThenBy(x => x.BandId),

                ("GenreName", "desc") => query.OrderByDescending(x => x.GenreName).ThenBy(x => x.BandId),
                ("GenreName", _) => query.OrderBy(x => x.GenreName).ThenBy(x => x.BandId),

                ("Characteristics", "desc") => query.OrderByDescending(x => x.Characteristics).ThenBy(x => x.BandId),
                ("Characteristics", _) => query.OrderBy(x => x.Characteristics).ThenBy(x => x.BandId),

                _ => query.OrderBy(x => x.Name).ThenBy(x => x.BandId)
            };

            //pageNumber ??= 1;
            //pageSize ??= 3;

            ViewBag.SortBy = sortBy;
            ViewBag.SortDir = sortDir;
            ViewBag.CurrentFilter = searchString;
            ViewBag.PageSize = pageSize;

            var paged = query.ToPagedList(pageNumber, pageSize);
            return View(paged);
        }

        // GET: Band/Details/5
        public async Task<IActionResult> Details(int? id)
        {
            if (id == null)
            {
                return NotFound();
            }

            var band = await _context.Band
                .Include(b => b.Genre)
                .FirstOrDefaultAsync(m => m.BandId == id);
            if (band == null)
            {
                return NotFound();
            }

            return View(band);
        }

        // GET: Band/Create
        public IActionResult Create()
        {
            ViewData["GenreId"] = new SelectList(_context.Genre, "GenreID", "Name");
            return View();
        }

        // POST: Band/Create
        // To protect from overposting attacks, enable the specific properties you want to bind to.
        // For more details, see http://go.microsoft.com/fwlink/?LinkId=317598.
        [HttpPost]
        [ValidateAntiForgeryToken]
        public async Task<IActionResult> Create([Bind("BandId,Name,FormedYear,Members,GenreId")] Band band)
        {
            if (ModelState.IsValid)
            {
                _context.Add(band);
                await _context.SaveChangesAsync();
                return RedirectToAction(nameof(Index));
            }
            ViewData["GenreId"] = new SelectList(_context.Genre, "GenreID", "Name", band.GenreId);
            return View(band);
        }

        // GET: Band/Edit/5
        public async Task<IActionResult> Edit(int? id)
        {
            if (id == null)
            {
                return NotFound();
            }

            var band = await _context.Band.FindAsync(id);
            if (band == null)
            {
                return NotFound();
            }
            ViewData["GenreId"] = new SelectList(_context.Genre, "GenreID", "Name", band.GenreId);
            return View(band);
        }

        // POST: Band/Edit/5
        // To protect from overposting attacks, enable the specific properties you want to bind to.
        // For more details, see http://go.microsoft.com/fwlink/?LinkId=317598.
        [HttpPost]
        [ValidateAntiForgeryToken]
        public async Task<IActionResult> Edit(int id, [Bind("BandId,Name,FormedYear,Members,GenreId")] Band band)
        {
            if (id != band.BandId)
            {
                return NotFound();
            }

            if (ModelState.IsValid)
            {
                try
                {
                    _context.Update(band);
                    await _context.SaveChangesAsync();
                }
                catch (DbUpdateConcurrencyException)
                {
                    if (!BandExists(band.BandId))
                    {
                        return NotFound();
                    }
                    else
                    {
                        throw;
                    }
                }
                return RedirectToAction(nameof(Index));
            }
            ViewData["GenreId"] = new SelectList(_context.Genre, "GenreID", "Name", band.GenreId);
            return View(band);
        }

        // GET: Band/Delete/5
        public async Task<IActionResult> Delete(int? id)
        {
            if (id == null)
            {
                return NotFound();
            }

            var band = await _context.Band
                .Include(b => b.Genre)
                .FirstOrDefaultAsync(m => m.BandId == id);
            if (band == null)
            {
                return NotFound();
            }

            return View(band);
        }

        // POST: Band/Delete/5
        [HttpPost, ActionName("Delete")]
        [ValidateAntiForgeryToken]
        public async Task<IActionResult> DeleteConfirmed(int id)
        {
            var band = await _context.Band.FindAsync(id);
            if (band != null)
            {
                _context.Band.Remove(band);
            }

            await _context.SaveChangesAsync();
            return RedirectToAction(nameof(Index));
        }

        private bool BandExists(int id)
        {
            return _context.Band.Any(e => e.BandId == id);
        }
    }
}
