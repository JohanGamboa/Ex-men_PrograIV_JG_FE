using System;
using System.Collections.Generic;
using System.Linq;
using System.Web;
using System.Web.Mvc;
using System.Data.Entity; 
using JG_FE_EP1.Models;   

namespace JG_FE_EP1.Controllers
{
    public class HomeController : Controller
    {
        private DigimonContext db = new DigimonContext();

        public ActionResult Index()
        {
            var digimones = db.Digimones.ToList();
            var ataques = db.Ataques.Include(a => a.Digimon).ToList();

            ViewBag.Digimones = digimones;
            ViewBag.Ataques = ataques;

            return View();
        }

        public ActionResult About()
        {
            ViewBag.Message = "Descripción de la aplicación Digimon";
            return View();
        }

        public ActionResult Contact()
        {
            ViewBag.Message = "Página de contacto";
            return View();
        }
    }
}