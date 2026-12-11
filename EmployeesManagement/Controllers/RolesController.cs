using Microsoft.AspNetCore.Mvc;
using Microsoft.EntityFrameworkCore;
using EmployeesManagement.Data;
using EmployeesManagement.Models;

namespace EmployeesManagement.Controllers
{
    public class RolesController : Controller
    {
        private readonly ApplicationDbContext _context;
        public RolesController(ApplicationDbContext context)
        {
            _context = context;
        }
        
        //INDEX
        public async Task<IActionResult> Index()
        {
            var listaRoles = await _context.Roles.OrderBy(e => e.cargo).ToListAsync();
            return View(listaRoles);
        }

        // CREATE
        public IActionResult Create()
        {
            return View();
        }
        
        [HttpPost]
        [ValidateAntiForgeryToken]
        public async Task<IActionResult> Create(Role cargos)
        {
            if (ModelState.IsValid)
            {
                _context.Add(cargos);

                await _context.SaveChangesAsync();
                return RedirectToAction(nameof(Index));
            }
            return View(cargos);
        }

        // EDIT
        public async Task<IActionResult> Edit(int? id)
        {
            if (id == null) return NotFound();
            var cargos = await _context.Roles.FindAsync(id);
            if (cargos == null) return NotFound();
            return View(cargos);
        }

        [HttpPost]
        [ValidateAntiForgeryToken]
        public async Task<IActionResult> Edit(int id, Role cargos)
        {
            if (id != cargos.Id) return NotFound();
            if (ModelState.IsValid)
            {
                _context.Update(cargos);
                await _context.SaveChangesAsync();
                return RedirectToAction(nameof(Index));
            }
            return View(cargos);
        }

        // DELETE
        public async Task<IActionResult> Delete(int? id)
        {
            if (id == null) return NotFound();
            var cargos = await _context.Roles.FirstOrDefaultAsync(m => m.Id == id);
            if (cargos == null) return NotFound();
            return View(cargos);
        }

        [HttpPost, ActionName("Delete")]
        [ValidateAntiForgeryToken]
        public async Task<IActionResult> DeleteConfirmed(int id)
        {
            var cargos = await _context.Roles.FindAsync(id);
            if (cargos != null)
            {
                _context.Roles.Remove(cargos);
                await _context.SaveChangesAsync();
            }
            return RedirectToAction(nameof(Index));
        }
    }
}