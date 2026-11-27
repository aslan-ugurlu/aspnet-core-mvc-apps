using System;
using System.Collections.Generic;
using System.Linq;
using System.Threading.Tasks;
using Microsoft.AspNetCore.Mvc;
using Microsoft.AspNetCore.Mvc.Rendering;
using Microsoft.EntityFrameworkCore;
using CampBooking.Data;
using CampBooking.Models;

namespace CampBooking.Controllers
{
    public class kampsController : Controller
    {
        private readonly ApplicationDbContext _context;

        public kampsController(ApplicationDbContext context)
        {
            _context = context;
        }

        // GET: kamps
        public async Task<IActionResult> Index()
        {
            return View(await _context.kamp.ToListAsync());
        }

        // GET: kamps/Details/5
        public async Task<IActionResult> Details(int? id)
        {
            if (id == null)
            {
                return NotFound();
            }

            var kamp = await _context.kamp
                .FirstOrDefaultAsync(m => m.ID == id);
            if (kamp == null)
            {
                return NotFound();
            }

            return View(kamp);
        }

        // GET: kamps/Create
        public IActionResult Create()
        {
            return View();
        }

        // POST: kamps/Create
        // To protect from overposting attacks, enable the specific properties you want to bind to.
        // For more details, see http://go.microsoft.com/fwlink/?LinkId=317598.
        [HttpPost]
        [ValidateAntiForgeryToken]
        public async Task<IActionResult> Create([Bind("ID,Kamp_adi,Kisi_Sayisi,Ucret")] kamp kamp)
        {
            if (ModelState.IsValid)
            {
                _context.Add(kamp);
                await _context.SaveChangesAsync();
                return RedirectToAction(nameof(Index));
            }
            return View(kamp);
        }

        // GET: kamps/Edit/5
        public async Task<IActionResult> Edit(int? id)
        {
            if (id == null)
            {
                return NotFound();
            }

            var kamp = await _context.kamp.FindAsync(id);
            if (kamp == null)
            {
                return NotFound();
            }
            return View(kamp);
        }

        // POST: kamps/Edit/5
        // To protect from overposting attacks, enable the specific properties you want to bind to.
        // For more details, see http://go.microsoft.com/fwlink/?LinkId=317598.
        [HttpPost]
        [ValidateAntiForgeryToken]
        public async Task<IActionResult> Edit(int id, [Bind("ID,Kamp_adi,Kisi_Sayisi,Ucret")] kamp kamp)
        {
            if (id != kamp.ID)
            {
                return NotFound();
            }

            if (ModelState.IsValid)
            {
                try
                {
                    _context.Update(kamp);
                    await _context.SaveChangesAsync();
                }
                catch (DbUpdateConcurrencyException)
                {
                    if (!kampExists(kamp.ID))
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
            return View(kamp);
        }

        // GET: kamps/Delete/5
        public async Task<IActionResult> Delete(int? id)
        {
            if (id == null)
            {
                return NotFound();
            }

            var kamp = await _context.kamp
                .FirstOrDefaultAsync(m => m.ID == id);
            if (kamp == null)
            {
                return NotFound();
            }

            return View(kamp);
        }

        // POST: kamps/Delete/5
        [HttpPost, ActionName("Delete")]
        [ValidateAntiForgeryToken]
        public async Task<IActionResult> DeleteConfirmed(int id)
        {
            var kamp = await _context.kamp.FindAsync(id);
            if (kamp != null)
            {
                _context.kamp.Remove(kamp);
            }

            await _context.SaveChangesAsync();
            return RedirectToAction(nameof(Index));
        }

        private bool kampExists(int id)
        {
            return _context.kamp.Any(e => e.ID == id);
        }
    }
}
