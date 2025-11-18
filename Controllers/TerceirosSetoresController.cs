using System;
using System.Collections.Generic;
using System.Linq;
using System.Threading.Tasks;
using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Mvc;
using Microsoft.AspNetCore.Mvc.Rendering;
using Microsoft.EntityFrameworkCore;
using MvcNDD.Data;
using MvcNDD.Models;

namespace MvcNDD.Controllers
{
    public class TerceirosSetoresController : Controller
    {
        private readonly ApplicationDbContext _context;

        public TerceirosSetoresController(ApplicationDbContext context)
        {
            _context = context;
        }
        [Authorize]
        // GET: TerceirosSetores
        public async Task<IActionResult> Index()
        {
            return View(await _context.TerceirosSetores.ToListAsync());
        }
        
        // GET: TerceirosSetores/Details/5
        public async Task<IActionResult> Details(int? id)
        {
            if (id == null)
            {
                return NotFound();
            }

            var terceiroSetor = await _context.TerceirosSetores
                .FirstOrDefaultAsync(m => m.Id == id);
            if (terceiroSetor == null)
            {
                return NotFound();
            }

            return View(terceiroSetor);
        }
        [Authorize(Roles = "Admin")]
        // GET: TerceirosSetores/Create
        public IActionResult Create()
        {
            return View();
        }

        // POST: TerceirosSetores/Create
        // To protect from overposting attacks, enable the specific properties you want to bind to.
        // For more details, see http://go.microsoft.com/fwlink/?LinkId=317598.
        [HttpPost]
        [ValidateAntiForgeryToken]
        public async Task<IActionResult> Create([Bind("Id,RazaoSocial,CNPJ,Entidade")] TerceiroSetor terceiroSetor)
        {
            if (ModelState.IsValid)
            {
                _context.Add(terceiroSetor);
                await _context.SaveChangesAsync();
                return RedirectToAction(nameof(Index));
            }
            return View(terceiroSetor);
        }
        [Authorize(Roles = "Admin")]
        // GET: TerceirosSetores/Edit/5
        public async Task<IActionResult> Edit(int? id)
        {
            if (id == null)
            {
                return NotFound();
            }

            var terceiroSetor = await _context.TerceirosSetores.FindAsync(id);
            if (terceiroSetor == null)
            {
                return NotFound();
            }
            return View(terceiroSetor);
        }

        // POST: TerceirosSetores/Edit/5
        // To protect from overposting attacks, enable the specific properties you want to bind to.
        // For more details, see http://go.microsoft.com/fwlink/?LinkId=317598.
        [HttpPost]
        [ValidateAntiForgeryToken]
        public async Task<IActionResult> Edit(int id, [Bind("Id,RazaoSocial,CNPJ,Entidade")] TerceiroSetor terceiroSetor)
        {
            if (id != terceiroSetor.Id)
            {
                return NotFound();
            }

            if (ModelState.IsValid)
            {
                try
                {
                    _context.Update(terceiroSetor);
                    await _context.SaveChangesAsync();
                }
                catch (DbUpdateConcurrencyException)
                {
                    if (!TerceiroSetorExists(terceiroSetor.Id))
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
            return View(terceiroSetor);
        }
        [Authorize(Roles = "Admin")]
        // GET: TerceirosSetores/Delete/5
        public async Task<IActionResult> Delete(int? id)
        {
            if (id == null)
            {
                return NotFound();
            }

            var terceiroSetor = await _context.TerceirosSetores
                .FirstOrDefaultAsync(m => m.Id == id);
            if (terceiroSetor == null)
            {
                return NotFound();
            }

            return View(terceiroSetor);
        }

        // POST: TerceirosSetores/Delete/5
        [HttpPost, ActionName("Delete")]
        [ValidateAntiForgeryToken]
        public async Task<IActionResult> DeleteConfirmed(int id)
        {
            var terceiroSetor = await _context.TerceirosSetores.FindAsync(id);
            if (terceiroSetor != null)
            {
                _context.TerceirosSetores.Remove(terceiroSetor);
            }

            await _context.SaveChangesAsync();
            return RedirectToAction(nameof(Index));
        }

        private bool TerceiroSetorExists(int id)
        {
            return _context.TerceirosSetores.Any(e => e.Id == id);
        }
    }
}
