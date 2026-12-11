using Microsoft.AspNetCore.Mvc;
using Microsoft.EntityFrameworkCore;
using EmployeesManagement.Data;
using EmployeesManagement.Models;

namespace EmployeesManagement.Controllers
{
    public class ServicesController : Controller
    {
        private readonly ApplicationDbContext _context;
        public ServicesController(ApplicationDbContext context)
        {
            _context = context;
        }
        
        //INDEX
        public async Task<IActionResult> Index()
        {
            var listaServicos = await _context.Services.OrderBy(e => e.Servico).ToListAsync();
            return View(listaServicos);
        }

        // CREATE
        public IActionResult Create()
        {
            return View();
        }
        
        [HttpPost]
        [ValidateAntiForgeryToken]
        public async Task<IActionResult> Create(Service servicos)
        {
            if (ModelState.IsValid)
            {
                _context.Add(servicos);

                await _context.SaveChangesAsync();
                return RedirectToAction(nameof(Index));
            }
            return View(servicos);
        }

        // EDIT
        public async Task<IActionResult> Edit(int? id)
        {
            if (id == null) return NotFound();
            var servicos = await _context.Services.FindAsync(id);
            if (servicos == null) return NotFound();
            return View(servicos);
        }

        [HttpPost]
        [ValidateAntiForgeryToken]
        public async Task<IActionResult> Edit(int id, Service servicos)
        {
            if (id != servicos.Id) return NotFound();
            if (ModelState.IsValid)
            {
                _context.Update(servicos);
                await _context.SaveChangesAsync();
                return RedirectToAction(nameof(Index));
            }
            return View(servicos);
        }

        // DELETE
        public async Task<IActionResult> Delete(int? id)
        {
            if (id == null) return NotFound();
            var servicos = await _context.Services.FirstOrDefaultAsync(m => m.Id == id);
            if (servicos == null) return NotFound();
            return View(servicos);
        }

        [HttpPost, ActionName("Delete")]
        [ValidateAntiForgeryToken]
        public async Task<IActionResult> DeleteConfirmed(int id)
        {
            var servicos = await _context.Services.FindAsync(id);
            if (servicos != null)
            {
                _context.Services.Remove(servicos);
                await _context.SaveChangesAsync();
            }
            return RedirectToAction(nameof(Index));
        }
    }
}