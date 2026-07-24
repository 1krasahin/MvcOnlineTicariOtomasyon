using System;
using System.Collections.Generic;
using System.Linq;
using System.Runtime.InteropServices;
using System.Web;
using System.Web.Mvc;
using StajProject.Models.Siniflar;
namespace StajProject.Controllers
{
    public class DepartmanController : Controller
    {
        //GET:Departman
        Context c = new Context();

        public ActionResult Index()
        {
            var degerler = c.Departmens.Where(x => x.Durum == true).ToList();
            return View(degerler);
        }

        [HttpGet]
        public ActionResult DepartmanEkle()
        {
            return View();
        }
        [HttpPost]
        public ActionResult DepartmanEkle(Departman d)
        {
            d.Durum = true;
            c.Departmens.Add(d);
            c.SaveChanges();
            return RedirectToAction("Index");
        }

        public ActionResult DepartmanSil(int id)
        {
            var dpr = c.Departmens.Find(id);
            dpr.Durum = false;
            c.SaveChanges();
            return RedirectToAction("Index");
        }

        public ActionResult DepartmanGetir(int id)
        {
            var departman = c.Departmens.Find(id);
            return View("DepartmanGetir", departman);
        }
        public ActionResult DepartmanGüncelle(Departman p)
        {
            var depr = c.Departmens.Find(p.Departmanİd);
            //hangi adrese atayacaksın=atadığın yeni değer
            depr.DepartmanAd = p.DepartmanAd;
            c.SaveChanges();
            return RedirectToAction("Index");

        }
        public ActionResult DepartmanDetay(int id)
        {
            var degerler = c.Personels.Where(x => x.Departmanid == id).ToList();

            var dept = c.Departmens.Where(x => x.Departmanİd == id).Select(y => y.DepartmanAd).FirstOrDefault();
            ViewBag.d = dept;
            return View(degerler);
        }
        public ActionResult DepartmanPersonelSatis(int id) 
        {
            var degerler =c.SatisHarekets.Where(x=>x.Personelid==id).ToList();
            var per = c.Personels.Where(x=>x.Personelİd==id).Select(y=>y.PersonelAd+y.PersonelSoyad).FirstOrDefault();

            ViewBag.dpers = per;
            
            return View(degerler);
        }
    }
}

