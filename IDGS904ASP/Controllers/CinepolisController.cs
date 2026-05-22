using IDGS904ASP.Models;
using System.Web.Mvc;

namespace IDGS904ASP.Controllers
{
    public class CinepolisController : Controller
    {
        public ActionResult Index()
        {
            return View(new Cinepolis());
        }

        [HttpPost]
        public ActionResult Index(Cinepolis datos)
        {
            double costoBoleto = 12.00;
            double subtotal;
            double descuento = 0;
            double totalPagar;

            int limite = datos.CantidadCompradores * 7;

            if (datos.CantidadBoletos > limite)
            {
                ViewBag.Mensaje = "La cantidad de boletos excede el límite permitido";
                return View(datos);
            }

            subtotal = datos.CantidadBoletos * costoBoleto;

            if (datos.CantidadBoletos >= 3 && datos.CantidadBoletos <= 5)
            {
                descuento = subtotal * 0.10;
            }
            else if (datos.CantidadBoletos > 5)
            {
                descuento = subtotal * 0.15;
            }

            totalPagar = subtotal - descuento;

            if (datos.Tarjeta)
            {
                totalPagar = totalPagar - (totalPagar * 0.10);
            }

            ViewBag.Cliente = datos.Nombre;
            ViewBag.Resultado = totalPagar;

            return View(datos);
        }
    }
}