using System;
using System.Collections.Generic;
using System.Linq;
using System.Web;
using System.Web.Mvc;
using StajProject.Models.Siniflar;

namespace StajProject.Controllers
{
    public class GalleriController : Controller
    {
        Context c = new Context();

        public ActionResult Index()
        {
            List<Urun> urunler = c.Uruns.ToList();
            return View(urunler);
        }
    }
}