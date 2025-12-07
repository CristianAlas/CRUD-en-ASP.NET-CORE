using System.Diagnostics;
using Microsoft.AspNetCore.Mvc.Rendering;
using Microsoft.EntityFrameworkCore;
using Microsoft.AspNetCore.Mvc;
using CRUDCORE.Models.ViewModels;
using CRUDCORE.Models;


namespace CRUDCORE.Controllers;

public class HomeController : Controller
{
    private readonly DBCRUDCOREContext _DBContext;

    public HomeController(DBCRUDCOREContext context)
    {
        _DBContext = context;
    }

    public IActionResult Index()
    {
        List<Empleado> lista = _DBContext.Empleados
            .Include(e => e.oCargo)
            .ToList();
        return View(lista);
    }

    [HttpGet]
    public IActionResult Empleado_Detalle(int idEmpleado)
    {
        EmpleadoVM oEmpleadoVm = new EmpleadoVM()
        {
            oEmpleado = new Empleado(),
            oListaCargo = _DBContext.Cargos.Select(cargo => new SelectListItem()
            {
                Text = cargo.Descripcion,
                Value = cargo.IdCargo.ToString()
            }).ToList()
        };  
        
        if(idEmpleado !=0)
        {
            oEmpleadoVm.oEmpleado = _DBContext.Empleados.Find(idEmpleado);
        }
        
        return View(oEmpleadoVm);
    }

    [HttpPost]
    public IActionResult Empleado_Detalle(EmpleadoVM oEmpleadoVM)
    {
        if(oEmpleadoVM.oEmpleado.IdEmpleado == 0)
        {
            //Nuevo
            _DBContext.Empleados.Add(oEmpleadoVM.oEmpleado);
        }
        else
        {
            //Editar
            _DBContext.Empleados.Update(oEmpleadoVM.oEmpleado);
        }
        _DBContext.SaveChanges();

        return RedirectToAction("Index", "Home");
    }

    [HttpGet]
    public IActionResult Eliminar(int idEmpleado)
    {
        Empleado oEmpleado = _DBContext.Empleados.Include(c => c.oCargo).Where(e => e.IdEmpleado == idEmpleado).FirstOrDefault();

        return View(oEmpleado);
    }

    [HttpPost]
    public IActionResult Eliminar(Empleado oEmpleado)
    {
        _DBContext.Empleados.Remove(oEmpleado);
        _DBContext.SaveChanges();

        return RedirectToAction("Index", "Home");
    }

}
