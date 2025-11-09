using System;
using System.Linq;
using System.Threading.Tasks;
using ColegioSanJose.Data;
using ColegioSanJose.ViewModels;
using Microsoft.AspNetCore.Mvc;
using Microsoft.EntityFrameworkCore;

namespace ColegioSanJose.Controllers
{
    public class PromediosController : Controller
    {
        private readonly ColegioContext _context;

        public PromediosController(ColegioContext context)
        {
            _context = context;
        }

        // GET: /Promedios
        public async Task<IActionResult> Index()
        {
            var data = await _context.Alumnos
                .Select(a => new PromedioAlumnoViewModel
                {
                    AlumnoId = a.AlumnoId,
                    NombreCompleto = a.Nombre + " " + a.Apellido,
                    CantidadMaterias = a.Expedientes.Count(),
                    PromedioNotas = a.Expedientes.Any()
                        ? Math.Round(a.Expedientes.Average(e => e.NotaFinal), 2)
                        : 0
                })
                .OrderByDescending(x => x.PromedioNotas)
                .ToListAsync();

            return View(data);
        }
    }
}
