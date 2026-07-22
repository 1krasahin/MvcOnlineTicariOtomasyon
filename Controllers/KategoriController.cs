using System;
using System.Collections.Generic;
using System.Linq;
using System.Web;
using System.Web.Mvc;
using StajProject.Models.Siniflar;

namespace StajProject.Controllers
{
    public class KategoriController: Controller
    {
        //GEt:Kategori
        Context c=new Context();   
        public ActionResult Index()
        {
            var degerler=c.kategoris.ToList();
            return View(degerler);
        }

        [HttpGet]
        public ActionResult KategoriEkle()
        {
            return View();
        }
        [HttpPost]
        public ActionResult KategoriEkle( Kategori k)
        {
            c.kategoris.Add(k);
            c.SaveChanges();
            return RedirectToAction("Index");
        }
        public ActionResult KategoriSil(int id)
        {
            var ktg = c.kategoris.Find(id);
            c.kategoris.Remove(ktg);
            c.SaveChanges();
            return RedirectToAction("Index");
        }
        public ActionResult KategoriGetir(int id) 
        {
            var kategori= c.kategoris.Find(id);
            return View("KategoriGetir",kategori);
        }
        public ActionResult KategoriGüncelle(Kategori k) 
        {
            var ktgr=c.kategoris.Find(k.Kategoriİd);
            //hangi adrese atayacaksın=atadığın yeni değer
            ktgr.KategoriAd = k.KategoriAd;
            c.SaveChanges();
            return RedirectToAction("Index");

        }
    }
}
