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
    public class GenreController : Controller
    {
        private readonly On_thi_cuoi_kiContext _context;

        public GenreController(On_thi_cuoi_kiContext context)
        {
            _context = context;
        }

        // GET: Genre
        public async Task<IActionResult> Index(string? searchString, string? sortBy, string? sortDir, int pageNumber = 1, int pageSize = 3)
        {
            var query = _context.Genre.AsQueryable();

            if (!string.IsNullOrWhiteSpace(searchString))
            {
                var ss = searchString.Trim();

                //bool hasName = !string.IsNullOrEmpty(ss);
                //bool hasOrigin = !string.IsNullOrEmpty(ss);
                //bool hasCharacteristics = !string.IsNullOrEmpty(ss);

                query = query.Where(x =>
                    EF.Functions.Like(x.Name, $"%{ss}%") ||
                    EF.Functions.Like(x.Origin, $"%{ss}%") ||
                    EF.Functions.Like(x.Characteristics, $"%{ss}%")
                );
            }

            sortBy = (sortBy ?? "Name").Trim();
            sortDir = (sortDir ?? "asc").Trim().ToLower();

            query = (sortBy, sortDir) switch
            {
                ("Name", "desc") => query.OrderByDescending(x => x.Name).ThenBy(x => x.GenreID),
                ("Name", _) => query.OrderBy(x => x.Name).ThenBy(x => x.GenreID),

                ("Origin", "desc") => query.OrderByDescending(x => x.Origin).ThenBy(x => x.GenreID),
                ("Origin", _) => query.OrderBy(x => x.Origin).ThenBy(x => x.GenreID),

                ("Characteristics", "desc") => query.OrderByDescending(x => x.Characteristics).ThenBy(x => x.GenreID),
                ("Characteristics", _) => query.OrderBy(x => x.Characteristics).ThenBy(x => x.GenreID),

                _ => query.OrderBy(x => x.Name).ThenBy(x => x.GenreID)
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

        // GET: Genre/Details/5
        public async Task<IActionResult> Details(int? id)
        {
            if (id == null)
            {
                return NotFound();
            }

            var genre = await _context.Genre
                .FirstOrDefaultAsync(m => m.GenreID == id);
            if (genre == null)
            {
                return NotFound();
            }

            return View(genre);
        }

        // GET: Genre/Create
        public IActionResult Create()
        {
            return View();
        }

        // POST: Genre/Create
        // To protect from overposting attacks, enable the specific properties you want to bind to.
        // For more details, see http://go.microsoft.com/fwlink/?LinkId=317598.
        [HttpPost]
        [ValidateAntiForgeryToken]
        public async Task<IActionResult> Create([Bind("GenreID,Name,Origin,Characteristics")] Genre genre)
        {
            if (ModelState.IsValid)
            {
                _context.Add(genre);
                await _context.SaveChangesAsync();
                return RedirectToAction(nameof(Index));
            }
            return View(genre);
        }

        // GET: Genre/Edit/5
        public async Task<IActionResult> Edit(int? id)
        {
            if (id == null)
            {
                return NotFound();
            }

            var genre = await _context.Genre.FindAsync(id);
            if (genre == null)
            {
                return NotFound();
            }
            return View(genre);
        }

        // POST: Genre/Edit/5
        // To protect from overposting attacks, enable the specific properties you want to bind to.
        // For more details, see http://go.microsoft.com/fwlink/?LinkId=317598.
        [HttpPost]
        [ValidateAntiForgeryToken]
        public async Task<IActionResult> Edit(int id, [Bind("GenreID,Name,Origin,Characteristics")] Genre genre)
        {
            if (id != genre.GenreID)
            {
                return NotFound();
            }

            if (ModelState.IsValid)
            {
                try
                {
                    _context.Update(genre);
                    await _context.SaveChangesAsync();
                }
                catch (DbUpdateConcurrencyException)
                {
                    if (!GenreExists(genre.GenreID))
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
            return View(genre);
        }

        // GET: Genre/Delete/5
        public async Task<IActionResult> Delete(int? id)
        {
            if (id == null)
            {
                return NotFound();
            }

            var genre = await _context.Genre
                .FirstOrDefaultAsync(m => m.GenreID == id);
            if (genre == null)
            {
                return NotFound();
            }

            return View(genre);
        }

        // POST: Genre/Delete/5
        [HttpPost, ActionName("Delete")]
        [ValidateAntiForgeryToken]
        public async Task<IActionResult> DeleteConfirmed(int id)
        {
            var genre = await _context.Genre.FindAsync(id);
            if (genre != null)
            {
                _context.Genre.Remove(genre);
            }

            await _context.SaveChangesAsync();
            return RedirectToAction(nameof(Index));
        }

        private bool GenreExists(int id)
        {
            return _context.Genre.Any(e => e.GenreID == id);
        }
    }
}
