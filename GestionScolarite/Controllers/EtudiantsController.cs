
using Microsoft.AspNetCore.Mvc;
using Microsoft.EntityFrameworkCore;
using GestionScolarite.Models;
using GestionScolarite.Data;

public class EtudiantsController : Controller
{
    private readonly ScolariteContext _context;

    public EtudiantsController(ScolariteContext context)
    {
        _context = context;
    }

    // GET: ETUDIANTS
    public async Task<IActionResult> Index()    
    {
        return View(await _context.Etudiants.ToListAsync());
    }

    // GET: ETUDIANTS/Details/5
    public async Task<IActionResult> Details(int? etudiantid)
    {
        if (etudiantid == null)
        {
            return NotFound();
        }

        var etudiant = await _context.Etudiants
            .FirstOrDefaultAsync(m => m.EtudiantId == etudiantid);
        if (etudiant == null)
        {
            return NotFound();
        }

        return View(etudiant);
    }

    // GET: ETUDIANTS/Create
    public IActionResult Create()
    {
        return View();
    }

    // POST: ETUDIANTS/Create
    // To protect from overposting attacks, enable the specific properties you want to bind to.
    // For more details, see http://go.microsoft.com/fwlink/?LinkId=317598.
    [HttpPost]
    [ValidateAntiForgeryToken]
    public async Task<IActionResult> Create([Bind("EtudiantId,Nom,Prenom,Email,DateNaissance,FiliereId,Filiere")] Etudiant etudiant)
    {

        var f = await _context.Filieres.FindAsync(etudiant.FiliereId);

        etudiant.Filiere = f ?? new Filiere();


       
            _context.Add(etudiant);
            await _context.SaveChangesAsync();
            return RedirectToAction(nameof(Index));
     
        return View(etudiant);
    }

    // GET: ETUDIANTS/Edit/5
    public async Task<IActionResult> Edit(int? etudiantid)
    {
        if (etudiantid == null)
        {
            return NotFound();
        }

        var etudiant = await _context.Etudiants.FindAsync(etudiantid);
        if (etudiant == null)
        {
            return NotFound();
        }
        return View(etudiant);
    }

    // POST: ETUDIANTS/Edit/5
    // To protect from overposting attacks, enable the specific properties you want to bind to.
    // For more details, see http://go.microsoft.com/fwlink/?LinkId=317598.
    [HttpPost]
    [ValidateAntiForgeryToken]
    public async Task<IActionResult> Edit(int? etudiantid, [Bind("EtudiantId,Nom,Prenom,Email,DateNaissance,FiliereId,Filiere")] Etudiant etudiant)
    {
        if (etudiantid != etudiant.EtudiantId)
        {
            return NotFound();
        }

        if (ModelState.IsValid)
        {
            try
            {
                _context.Update(etudiant);
                await _context.SaveChangesAsync();
            }
            catch (DbUpdateConcurrencyException)
            {
                if (!EtudiantExists(etudiant.EtudiantId))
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
        return View(etudiant);
    }

    // GET: ETUDIANTS/Delete/5
    public async Task<IActionResult> Delete(int? etudiantid)
    {
        if (etudiantid == null)
        {
            return NotFound();
        }

        var etudiant = await _context.Etudiants
            .FirstOrDefaultAsync(m => m.EtudiantId == etudiantid);
        if (etudiant == null)
        {
            return NotFound();
        }

        return View(etudiant);
    }

    // POST: ETUDIANTS/Delete/5
    [HttpPost, ActionName("Delete")]
    [ValidateAntiForgeryToken]
    public async Task<IActionResult> DeleteConfirmed(int? etudiantid)
    {
        var etudiant = await _context.Etudiants.FindAsync(etudiantid);
        if (etudiant != null)
        {
            _context.Etudiants.Remove(etudiant);
        }

        await _context.SaveChangesAsync();
        return RedirectToAction(nameof(Index));
    }

    private bool EtudiantExists(int? etudiantid)
    {
        return _context.Etudiants.Any(e => e.EtudiantId == etudiantid);
    }
}
