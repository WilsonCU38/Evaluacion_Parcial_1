
using Microsoft.AspNetCore.Mvc;
using Microsoft.EntityFrameworkCore;
using Evaluacion_Parcial_1.Models;

public class ProductoController : Controller
{
    private readonly EvaluacionDBContext _context;

    public ProductoController(EvaluacionDBContext context)
    {
        _context = context;
    }

    // GET: PRODUCTOMODELS
    public async Task<IActionResult> Index()    
    {
        return View(await _context.Producto.ToListAsync());
    }

    // GET: PRODUCTOMODELS/Details/5
    public async Task<IActionResult> Details(int? id)
    {
        if (id == null)
        {
            return NotFound();
        }

        var productomodel = await _context.Producto
            .FirstOrDefaultAsync(m => m.Id == id);
        if (productomodel == null)
        {
            return NotFound();
        }

        return View(productomodel);
    }

    // GET: PRODUCTOMODELS/Create
    public IActionResult Create()
    {
        return View();
    }

    // POST: PRODUCTOMODELS/Create
    // To protect from overposting attacks, enable the specific properties you want to bind to.
    // For more details, see http://go.microsoft.com/fwlink/?LinkId=317598.
    [HttpPost]
    [ValidateAntiForgeryToken]
    public async Task<IActionResult> Create([Bind("Id,Nombre,Talla,Color,Precio")] ProductoModel productomodel)
    {
        if (ModelState.IsValid)
        {
            _context.Add(productomodel);
            await _context.SaveChangesAsync();
            return RedirectToAction(nameof(Index));
        }
        return View(productomodel);
    }

    // GET: PRODUCTOMODELS/Edit/5
    public async Task<IActionResult> Edit(int? id)
    {
        if (id == null)
        {
            return NotFound();
        }

        var productomodel = await _context.Producto.FindAsync(id);
        if (productomodel == null)
        {
            return NotFound();
        }
        return View(productomodel);
    }

    // POST: PRODUCTOMODELS/Edit/5
    // To protect from overposting attacks, enable the specific properties you want to bind to.
    // For more details, see http://go.microsoft.com/fwlink/?LinkId=317598.
    [HttpPost]
    [ValidateAntiForgeryToken]
    public async Task<IActionResult> Edit(int? id, [Bind("Id,Nombre,Talla,Color,Precio")] ProductoModel productomodel)
    {
        if (id != productomodel.Id)
        {
            return NotFound();
        }

        if (ModelState.IsValid)
        {
            try
            {
                _context.Update(productomodel);
                await _context.SaveChangesAsync();
            }
            catch (DbUpdateConcurrencyException)
            {
                if (!ProductoModelExists(productomodel.Id))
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
        return View(productomodel);
    }

    // GET: PRODUCTOMODELS/Delete/5
    public async Task<IActionResult> Delete(int? id)
    {
        if (id == null)
        {
            return NotFound();
        }

        var productomodel = await _context.Producto
            .FirstOrDefaultAsync(m => m.Id == id);
        if (productomodel == null)
        {
            return NotFound();
        }

        return View(productomodel);
    }

    // POST: PRODUCTOMODELS/Delete/5
    [HttpPost, ActionName("Delete")]
    [ValidateAntiForgeryToken]
    public async Task<IActionResult> DeleteConfirmed(int? id)
    {
        var productomodel = await _context.Producto.FindAsync(id);
        if (productomodel != null)
        {
            _context.Producto.Remove(productomodel);
        }

        await _context.SaveChangesAsync();
        return RedirectToAction(nameof(Index));
    }

    private bool ProductoModelExists(int? id)
    {
        return _context.Producto.Any(e => e.Id == id);
    }
}
