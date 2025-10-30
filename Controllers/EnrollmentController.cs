using Microsoft.AspNetCore.Mvc;
using Microsoft.AspNetCore.Mvc.Rendering;
using Microsoft.EntityFrameworkCore;
using PracticaZR.Infrastructure;
using PracticaZR.Models;

namespace PracticaZR.Controllers
{
    public class EnrollmentController : Controller
    {
        private readonly AppDbContext _context;

        public EnrollmentController(AppDbContext context)
        {
            _context = context;
        }

        // Helper privado para cargar datos necesarios en vistas (students, courses)
        private async Task LoadDataAsync()
        {
            var students = await _context.Students.AsNoTracking().ToListAsync();
            var courses = await _context.Courses.AsNoTracking().ToListAsync();

            // ViewBag se usa para enviar listas a la vista (dropdowns)
            ViewBag.Students = new SelectList(students, "Id", "Name");
            ViewBag.Courses = new SelectList(courses, "Id", "Name");
        }

        // INDEX: lista todas las inscripciones con datos relacionados
        [HttpGet]
        public async Task<IActionResult> Index()
        {
            var enrollments = await _context.Enrollments
                .Include(e => e.Student)
                .Include(e => e.Course)
                .AsNoTracking()
                .ToListAsync();

            return View(enrollments);
        }

        // GET: Create - muestra formulario
        [HttpGet]
        public async Task<IActionResult> Create()
        {
            await LoadDataAsync();
            return View();
        }

        // POST: Create - recibe modelo y guarda
        [HttpPost]
        [ValidateAntiForgeryToken]
        public async Task<IActionResult> Create(Enrollment enrollment)
        {
            try
            {
                if (ModelState.IsValid)
                {
                    _context.Enrollments.Add(enrollment);
                    await _context.SaveChangesAsync();
                    return RedirectToAction(nameof(Index));
                }
            }
            catch (DbUpdateException dbEx)
            {
                // log dbEx si tienes un logger
                ModelState.AddModelError("", "Error guardando en la base de datos.");
            }

            // Si algo falla, recargamos los dropdowns y devolvemos la vista con errores
            await LoadDataAsync();
            return View(enrollment);
        }

        // GET: Details
        [HttpGet]
        public async Task<IActionResult> Details(int? id)
        {
            if (id == null) return NotFound();

            var enrollment = await _context.Enrollments
                .Include(e => e.Student)
                .Include(e => e.Course)
                .AsNoTracking()
                .FirstOrDefaultAsync(e => e.Id == id);

            if (enrollment == null) return NotFound();

            return View(enrollment);
        }

        // GET: Edit
        [HttpGet]
        public async Task<IActionResult> Edit(int? id)
        {
            if (id == null) return NotFound();

            var enrollment = await _context.Enrollments.FindAsync(id);
            if (enrollment == null) return NotFound();

            await LoadDataAsync();
            return View(enrollment);
        }

        // POST: Edit
        [HttpPost]
        [ValidateAntiForgeryToken]
        public async Task<IActionResult> Edit(int id, Enrollment enrollment)
        {
            if (id != enrollment.Id) return BadRequest();

            if (!ModelState.IsValid)
            {
                await LoadDataAsync();
                return View(enrollment);
            }

            try
            {
                _context.Entry(enrollment).State = EntityState.Modified;
                await _context.SaveChangesAsync();
                return RedirectToAction(nameof(Index));
            }
            catch (DbUpdateConcurrencyException)
            {
                if (!EnrollmentExists(enrollment.Id)) return NotFound();
                throw;
            }
            catch (DbUpdateException)
            {
                ModelState.AddModelError("", "No se pudo actualizar la inscripción en la base de datos.");
            }

            await LoadDataAsync();
            return View(enrollment);
        }

        // GET: Delete (confirmación)
        [HttpGet]
        public async Task<IActionResult> Delete(int? id)
        {
            if (id == null) return NotFound();

            var enrollment = await _context.Enrollments
                .Include(e => e.Student)
                .Include(e => e.Course)
                .AsNoTracking()
                .FirstOrDefaultAsync(e => e.Id == id);

            if (enrollment == null) return NotFound();

            return View(enrollment);
        }

        // POST: DeleteConfirmed
        [HttpPost, ActionName("Delete")]
        [ValidateAntiForgeryToken]
        public async Task<IActionResult> DeleteConfirmed(int id)
        {
            var enrollment = await _context.Enrollments.FindAsync(id);
            if (enrollment == null) return NotFound();

            try
            {
                _context.Enrollments.Remove(enrollment);
                await _context.SaveChangesAsync();
                return RedirectToAction(nameof(Index));
            }
            catch (DbUpdateException)
            {
                ModelState.AddModelError("", "No se pudo eliminar la inscripción.");
                return View(enrollment);
            }
        }

        private bool EnrollmentExists(int id)
        {
            return _context.Enrollments.Any(e => e.Id == id);
        }
    }
}
