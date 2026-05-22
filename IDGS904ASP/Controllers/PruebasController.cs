using IDGS904ASP.Models;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Web;
using System.Web.Mvc;

namespace IDGS904ASP.Controllers
{
    public class PruebasController : Controller
    {
        // GET: Pruebas
        public ActionResult Index()
        {
            return View();
        }
        public ActionResult Contacto()
        {
            ViewBag.Nombre = "Oscar";
            ViewBag.Titulo = "IDGS904";
            ViewData["Materia"] = "DWI";
            return View();
        }
        public ActionResult Empleado()
        {
            var Persona = new Persona()
            {
                Nombre = " Claudia",
                Edad = "24",
                Empleado = true,

                Nacimiento = new DateTime(2000, 1, 1)

            };
            ViewBag.Propiedad = Persona;
            return View();
        }

        public ActionResult Listas()
        {
            return View();
        }
    }
}