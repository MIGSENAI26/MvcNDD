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
    public class DocumentosDefinitivosController : Controller
    {
        private readonly ApplicationDbContext _context;

        public DocumentosDefinitivosController(ApplicationDbContext context)
        {
            _context = context;
        }

        // GET: DocumentosDefinitivos
        [Authorize]
        public async Task<IActionResult> Index()
        {
            return View(await _context.DocumentosDefinitivos.ToListAsync());
        }
        
        // GET: DocumentosDefinitivos/Details/5
        public async Task<IActionResult> Details(int? id)
        {
            if (id == null)
            {
                return NotFound();
            }

            var documentoDefinitivo = await _context.DocumentosDefinitivos
                .FirstOrDefaultAsync(m => m.Id == id);
            if (documentoDefinitivo == null)
            {
                return NotFound();
            }

            return View(documentoDefinitivo);
        }
        [Authorize(Roles = "Admin")]
        // GET: DocumentosDefinitivos/Create
        public IActionResult Create()
        {
            return View();
        }

        // POST: DocumentosDefinitivos/Create
        // To protect from overposting attacks, enable the specific properties you want to bind to.
        // For more details, see http://go.microsoft.com/fwlink/?LinkId=317598.
        [HttpPost]
        [ValidateAntiForgeryToken]
        public async Task<IActionResult> Create([Bind("Id,DataCriacao,DataUpload,NomeArquivo,CaminhoArquivo,TipoArquivo,Responsavel,TempoArmazenamento")] DocumentoDefinitivo documentoDefinitivo)
        {
            if (ModelState.IsValid)
            {
                _context.Add(documentoDefinitivo);
                await _context.SaveChangesAsync();
                return RedirectToAction(nameof(Index));
            }
            return View(documentoDefinitivo);
        }
        [Authorize(Roles = "Admin")]
        // GET: DocumentosDefinitivos/Edit/5
        public async Task<IActionResult> Edit(int? id)
        {
            if (id == null)
            {
                return NotFound();
            }

            var documentoDefinitivo = await _context.DocumentosDefinitivos.FindAsync(id);
            if (documentoDefinitivo == null)
            {
                return NotFound();
            }
            return View(documentoDefinitivo);
        }

        // POST: DocumentosDefinitivos/Edit/5
        // To protect from overposting attacks, enable the specific properties you want to bind to.
        // For more details, see http://go.microsoft.com/fwlink/?LinkId=317598.
        [HttpPost]
        [ValidateAntiForgeryToken]
        public async Task<IActionResult> Edit(int id, [Bind("Id,DataCriacao,DataUpload,NomeArquivo,CaminhoArquivo,TipoArquivo,Responsavel,TempoArmazenamento")] DocumentoDefinitivo documentoDefinitivo)
        {
            if (id != documentoDefinitivo.Id)
            {
                return NotFound();
            }

            if (ModelState.IsValid)
            {
                try
                {
                    _context.Update(documentoDefinitivo);
                    await _context.SaveChangesAsync();
                }
                catch (DbUpdateConcurrencyException)
                {
                    if (!DocumentoDefinitivoExists(documentoDefinitivo.Id))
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
            return View(documentoDefinitivo);
        }
        [Authorize(Roles = "Admin")]
        // GET: DocumentosDefinitivos/Delete/5
        public async Task<IActionResult> Delete(int? id)
        {
            if (id == null)
            {
                return NotFound();
            }

            var documentoDefinitivo = await _context.DocumentosDefinitivos
                .FirstOrDefaultAsync(m => m.Id == id);
            if (documentoDefinitivo == null)
            {
                return NotFound();
            }

            return View(documentoDefinitivo);
        }

        // POST: DocumentosDefinitivos/Delete/5
        [HttpPost, ActionName("Delete")]
        [ValidateAntiForgeryToken]
        public async Task<IActionResult> DeleteConfirmed(int id)
        {
            var documentoDefinitivo = await _context.DocumentosDefinitivos.FindAsync(id);
            if (documentoDefinitivo != null)
            {
                _context.DocumentosDefinitivos.Remove(documentoDefinitivo);
            }

            await _context.SaveChangesAsync();
            return RedirectToAction(nameof(Index));
        }

        private bool DocumentoDefinitivoExists(int id)
        {
            return _context.DocumentosDefinitivos.Any(e => e.Id == id);
        }
    }
}
