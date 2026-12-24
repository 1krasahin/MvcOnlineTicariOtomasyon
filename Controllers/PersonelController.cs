using System;
using System.Collections.Generic;
using System.Linq;
using System.Web;
using System.Web.Mvc;
using StajProject.Models.Siniflar;

namespace StajProject.Controllers
{
    public class PersonelController : Controller
    {
        Context c = new Context();
        //Get:Personeller

        public ActionResult Index()
        {
            var degerler = c.Personels.ToList();
            return View(degerler);
        }
        [HttpGet]
        public ActionResult PersonelEkle()
        {
            List<SelectListItem> deger1 = (from x in c.Departmens.ToList() // Departman tablosunun DbSet adı neyse onu yaz
                                           select new SelectListItem
                                           {
                                               Text = x.DepartmanAd,
                                               Value = x.Departmanİd.ToString()
                                           }).ToList();

            ViewBag.dgr1 = deger1;
            return View();
        }
        [HttpPost]
        public ActionResult PersonelEkle(Personel p)
        {
            c.Personels.Add(p);
            c.SaveChanges();
            return RedirectToAction("Index");
        }
        public ActionResult PersonelGetir(int id)
        {
            List<SelectListItem> deger1 = (from x in c.Departmens.ToList() // Departman tablosunun DbSet adı neyse onu yaz
                                           select new SelectListItem
                                           {
                                               Text = x.DepartmanAd,
                                               Value = x.Departmanİd.ToString()
                                           }).ToList();

            ViewBag.dgr1 = deger1;
            var prs = c.Personels.Find(id);
            return View ("PersonelGetir",prs);
        }
        public ActionResult PersonelGüncelle(Personel p)
        {
            var prsn=c.Personels.Find(p.Personelİd);
            prsn.PersonelAd = p.PersonelAd;
            prsn.PersonelSoyad= p.PersonelSoyad;
            prsn.PersonelGorsel = p.PersonelGorsel;
            prsn.Departmanid = p.Departmanid;
            c.SaveChanges();

            return RedirectToAction("Index");
        }
        public ActionResult PersonelListe()
        {
            return View();
        }
    }
}