using System;
using System.Collections.Generic;
using System.Linq;
using System.Web;
using System.Web.Mvc;
using StajProject.Models.Siniflar;

namespace StajProject.Controllers
{
    public class UrunDetayController:Controller
    {
        Context c = new Context();
        public ActionResult Index() 
        {
            Class1 Cs = new Class1();
            Cs.Deger1 = c.Uruns.Where(x => x.Urunİd == 1).ToList();
            Cs.Deger2 = c.Detays.Where(y => y.DetatId ==1).ToList();
            return View(Cs);
        }
    }
}