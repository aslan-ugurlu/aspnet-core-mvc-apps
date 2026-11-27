using System;
using System.Collections.Generic;
using System.Linq;
using System.Threading.Tasks;
using Microsoft.AspNetCore.Mvc;
using Microsoft.AspNetCore.Mvc.Rendering;
using Microsoft.EntityFrameworkCore;
using SchoolRegistry.Data;
using SchoolRegistry.Models;

namespace SchoolRegistry.Controllers
{
    public class okulsController : Controller
    {
        private readonly ApplicationDbContext _context;

        public okulsController(ApplicationDbContext context)
        {
            _context = context;
        }

        // GET: okuls
        public async Task<IActionResult> Index()
        {
            return View(await _context.okul.ToListAsync());
        }

        // GET: okuls/Details/5
        public async Task<IActionResult> Details(int? id)
        {
            if (id == null)
            {
                return NotFound();
            }

            var okul = await _context.okul
                .FirstOrDefaultAsync(m => m.Id == id);
            if (okul == null)
            {
                return NotFound();
            }

            return View(okul);
        }

        // GET: okuls/Create
        public IActionResult Create()
        {
            return View();
        }

        // POST: okuls/Create
        // To protect from overposting attacks, enable the specific properties you want to bind to.
        // For more details, see http://go.microsoft.com/fwlink/?LinkId=317598.
        [HttpPost]
        [ValidateAntiForgeryToken]
        public async Task<IActionResult> Create([Bind("Id,Okul_adi,Okul_kategorisi,Sehir,Ogrenci_sayisi")] okul okul)
        {
            if (ModelState.IsValid)
            {
                _context.Add(okul);
                await _context.SaveChangesAsync();
                return RedirectToAction(nameof(Index));
            }
            return View(okul);
        }

        // GET: okuls/Edit/5
        public async Task<IActionResult> Edit(int? id)
        {
            if (id == null)
            {
                return NotFound();
            }

            var okul = await _context.okul.FindAsync(id);
            if (okul == null)
            {
                return NotFound();
            }
            return View(okul);
        }

        // POST: okuls/Edit/5
        // To protect from overposting attacks, enable the specific properties you want to bind to.
        // For more details, see http://go.microsoft.com/fwlink/?LinkId=317598.
        [HttpPost]
        [ValidateAntiForgeryToken]
        public async Task<IActionResult> Edit(int id, [Bind("Id,Okul_adi,Okul_kategorisi,Sehir,Ogrenci_sayisi")] okul okul)
        {
            if (id != okul.Id)
            {
                return NotFound();
            }

            if (ModelState.IsValid)
            {
                try
                {
                    _context.Update(okul);
                    await _context.SaveChangesAsync();
                }
                catch (DbUpdateConcurrencyException)
                {
                    if (!okulExists(okul.Id))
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
            return View(okul);
        }

        // GET: okuls/Delete/5
        public async Task<IActionResult> Delete(int? id)
        {
            if (id == null)
            {
                return NotFound();
            }

            var okul = await _context.okul
                .FirstOrDefaultAsync(m => m.Id == id);
            if (okul == null)
            {
                return NotFound();
            }

            return View(okul);
        }

        // POST: okuls/Delete/5
        [HttpPost, ActionName("Delete")]
        [ValidateAntiForgeryToken]
        public async Task<IActionResult> DeleteConfirmed(int id)
        {
            var okul = await _context.okul.FindAsync(id);
            if (okul != null)
            {
                _context.okul.Remove(okul);
            }

            await _context.SaveChangesAsync();
            return RedirectToAction(nameof(Index));
        }

        private bool okulExists(int id)
        {
            return _context.okul.Any(e => e.Id == id);
        }
    }
}
