
using Evaluacion_Parcial_1.Models;
using Evaluacion_Parcial_1.Models.ViewModel;
using Microsoft.AspNetCore.Mvc;
using Microsoft.EntityFrameworkCore;

public class CompraController : Controller
{
    private readonly EvaluacionDBContext _context;

    public CompraController(EvaluacionDBContext context)
    {
        _context = context;
    }

    // GET: COMPRAMODELS
    public async Task<IActionResult> Index()    
    {
        //return View(await _context.Compra.ToListAsync());

        var compras = await _context.Compra
                .Include(c => c.Cliente)
                .Include(c => c.CompraDetalle)
                .ThenInclude(d => d.Producto)
                .ToListAsync();

        return View(compras);

    }

    // GET: COMPRAMODELS/Details/5
    public async Task<IActionResult> Details(int? id)
    {
        if (id == null)
        {
            return NotFound();
        }

        var compramodel = await _context.Compra
                .Include(c => c.Cliente)
                .Include(c => c.CompraDetalle)
                .ThenInclude(d => d.Producto)
                .FirstOrDefaultAsync(m => m.Id == id);

        if (compramodel == null)
        {
            return NotFound();
        }

        return View(compramodel);
    }

    // GET: COMPRAMODELS/Create
    public IActionResult Create()
    {
        var vm = new Evaluacion_Parcial_1.Models.ViewModel.CompraViewModel
        {
            Cliente = _context.Cliente.ToList(),
            Producto = _context.Producto.ToList(),
            DetalleCompraVista = new List<DetalleCompraVista>
        {
            new DetalleCompraVista()
        }
        };

        return View(vm);

    }

    // POST: COMPRAMODELS/Create
    // To protect from overposting attacks, enable the specific properties you want to bind to.
    // For more details, see http://go.microsoft.com/fwlink/?LinkId=317598.
    [HttpPost]
    [ValidateAntiForgeryToken]
    public async Task<IActionResult> Create(CompraViewModel compraViewModel)
    {
        if (ModelState.IsValid)
        {
            compraViewModel.Cliente = _context.Cliente.ToList();
            compraViewModel.Producto = _context.Producto.ToList();
            return View(compraViewModel);
        }

        var compra = new CompraModel
        {
            ClienteId = compraViewModel.ClienteId,
            FechaCompra = DateTime.Now
        };

        _context.Compra.Add(compra);
        await _context.SaveChangesAsync();

        foreach (var item in compraViewModel.DetalleCompraVista)
        {
            if (item.ProductoId != 0)
            {
                var detalle = new CompraDetalleModel
                {
                    CompraId = compra.Id,
                    ProductoId = item.ProductoId,
                    Cantidad = item.Cantidad,
                    PrecioUnitario = item.PrecioUnitario
                };

                _context.CompraDetalle.Add(detalle);
            }
        }

        await _context.SaveChangesAsync();

        return RedirectToAction(nameof(Index));
    }

    // GET: COMPRAMODELS/Edit/5
    public async Task<IActionResult> Edit(int? id)
    {
        if (id == null)
        {
            return NotFound();
        }

        var compramodel = await _context.Compra
                .Include(c => c.CompraDetalle)
                .FirstOrDefaultAsync(c => c.Id == id);

        if (compramodel == null)
        {
            return NotFound();
        }

        var compraViewModel = new CompraViewModel
        {
            ClienteId = compramodel.ClienteId,

            Cliente = _context.Cliente.ToList(),
            Producto = _context.Producto.ToList(),

            DetalleCompraVista = compramodel.CompraDetalle.Select(d => new DetalleCompraVista
            {
                ProductoId = d.ProductoId,
                Cantidad = d.Cantidad,
                PrecioUnitario = d.PrecioUnitario
            }).ToList()
        };

        ViewBag.Id = compramodel.Id;

        return View(compraViewModel);
    }

    // POST: COMPRAMODELS/Edit/5
    // To protect from overposting attacks, enable the specific properties you want to bind to.
    // For more details, see http://go.microsoft.com/fwlink/?LinkId=317598.
    [HttpPost]
    [ValidateAntiForgeryToken]
    public async Task<IActionResult> Edit(int? id, CompraViewModel compraViewModel)
    {
        if (!ModelState.IsValid)
        {
            compraViewModel.Cliente = _context.Cliente.ToList();
            compraViewModel.Producto = _context.Producto.ToList();
            return View(compraViewModel);
        }


        var compra = await _context.Compra
                .Include(c => c.CompraDetalle)
                .FirstOrDefaultAsync(c => c.Id == id);

        if (compra == null)
        {
            return NotFound();
        }

        compra.ClienteId = compraViewModel.ClienteId;

        _context.CompraDetalle.RemoveRange(compra.CompraDetalle);

        foreach (var item in compraViewModel.DetalleCompraVista)
        {
            if (item.ProductoId != 0)
            {
                var detalle = new CompraDetalleModel
                {
                    CompraId = compra.Id,
                    ProductoId = item.ProductoId,
                    Cantidad = item.Cantidad,
                    PrecioUnitario = item.PrecioUnitario
                };

                _context.CompraDetalle.Add(detalle);
            }
        }

        await _context.SaveChangesAsync();

        return RedirectToAction(nameof(Index));
    }

    // GET: COMPRAMODELS/Delete/5
    public async Task<IActionResult> Delete(int? id)
    {
        if (id == null)
        {
            return NotFound();
        }

        var compramodel = await _context.Compra
            .FirstOrDefaultAsync(m => m.Id == id);
        if (compramodel == null)
        {
            return NotFound();
        }

        return View(compramodel);
    }

    // POST: COMPRAMODELS/Delete/5
    [HttpPost, ActionName("Delete")]
    [ValidateAntiForgeryToken]
    public async Task<IActionResult> DeleteConfirmed(int? id)
    {
        var compramodel = await _context.Compra.FindAsync(id);
        if (compramodel != null)
        {
            _context.Compra.Remove(compramodel);
        }

        await _context.SaveChangesAsync();
        return RedirectToAction(nameof(Index));
    }

    private bool CompraModelExists(int? id)
    {
        return _context.Compra.Any(e => e.Id == id);
    }
}
