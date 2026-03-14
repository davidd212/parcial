using System;
using System.Collections.Generic;
using System.Linq;
using System.Web;
using System.Web.Mvc;
using Prueba.Models;

namespace Prueba.Controllers
{
    public class HomeController : Controller
    {
        
        public static List<string[]> alum = new List<string[]>();

        public ActionResult Index()
        {
            return View();
        }

        public ActionResult About()
        {
            ViewBag.Message = "Your application description page.";
            return View();
        }

        public ActionResult Contact()
        {
            ViewBag.Message = "Your contact page.";
            return View();
        }

        public ActionResult Prueba()
        {
            ViewBag.Message = "Mensaje de prueba.";
            return View();
        }

        public ActionResult Lista()
        {
            ViewBag.Message = "Lista de alumnos.";
            
            return View(alum);
        }

        [HttpPost]
        public ActionResult Agregar(string matricula, string nombre, string paterno, string materno, string carrera)
        {
            alum.Add(new string[] { matricula, nombre, paterno, materno, carrera });
            return RedirectToAction("Lista");
        }
        public ActionResult Producto()
        {

            return View();
            

        }
        public ActionResult Dinamica()
        {
            List<string> alumnos = new List<string>()
            {
                "David Aboyte",
                "Joel Rojas",
                "Gaddiel soto",
                "Mario soto",
                "Celia Payan "
            };

            return View(alumnos);
        }

        public ActionResult Bienvenida(string nombre)
        {
            ViewBag.Nombre = nombre;
            return View();
        }

        public ActionResult Griew()
        {
            var alumnos = new List<Alumno>()
            {
                new Alumno { Nombre = "David", ApellidoPaterno = "Aboyte", ApellidoMaterno = "Lopez", Matricula = "32323" },
                new Alumno { Nombre = "Joel", ApellidoPaterno = "Rojas", ApellidoMaterno = "Garcia", Matricula = "33234" },
                new Alumno { Nombre = "Gaddiel", ApellidoPaterno = "Soto", ApellidoMaterno = "Martinez", Matricula = "31342" },
                new Alumno { Nombre = "Mario", ApellidoPaterno = "Soto", ApellidoMaterno = "Hernandez", Matricula = "34212" },
                new Alumno { Nombre = "Celia", ApellidoPaterno = "Payan", ApellidoMaterno = "Mendoza", Matricula = "32322" }
            };

            return View(alumnos);
        }

    }
}