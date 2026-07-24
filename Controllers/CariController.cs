using System;
using System.Collections.Generic;
using System.Linq;
using System.Web;
using System.Web.Mvc;
using StajProject.Models.Siniflar;

namespace StajProject.Controllers
{
    public class CariController : Controller
    {
        Context c = new Context();
        //Get:Cariler
        public ActionResult Index()
        {
            var degerler = c.Carilers.Where(x=>x.Durum==true).ToList();
            return View(degerler);
        }
        [HttpGet]
        public ActionResult YeniCari()
        {
            return View();
        }
        [HttpPost]
        public ActionResult YeniCari(Cariler p)
        {
            p.Durum = true;
            c.Carilers.Add(p);
            c.SaveChanges();
            return RedirectToAction("Index");
        }
        public ActionResult CariSil(int id)
        {
            var cai = c.Carilers.Find(id);
            cai.Durum = false;
            c.SaveChanges();
            return RedirectToAction("Index");
        }
        public ActionResult CariGetir(int id) 
        {
            var cari=c.Carilers.Find(id);
            return View("CariGetir",cari);
        }
        public ActionResult CariGüncelle(Cariler p)
        {
            if (!ModelState.IsValid)
            {
                return View("CariGetir");
            }
            var cari = c.Carilers.Find(p.Cariİd);
            cari.CariAd = p.CariAd;
            cari.CariSoyad = p.CariSoyad;
            cari.CariMail = p.CariMail;
            cari.CariSehir = p.CariSehir;
            c.SaveChanges();
            return RedirectToAction("Index");
        }
        public ActionResult MüsteriSatis(int id) 
        {
            var degerler = c.SatisHarekets.Where(x => x.Cariid == id).ToList();
            var cr = c.Carilers.Where(x => x.Cariİd == id).Select(y => y.CariAd + " " + y.CariSoyad).FirstOrDefault();
           ViewBag.cari= cr;
            return View(degerler);
        }

    }
}