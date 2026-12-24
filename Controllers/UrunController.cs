using System;
using System.Collections.Generic;
using System.Linq;
using System.Web;
using System.Web.Mvc;
using StajProject.Models.Siniflar;
using System.Data.Entity;

namespace StajProject.Controllers
{
    public class UrunController : Controller
    {
        Context c = new Context();
        public ActionResult Index()
        {
            var urunler = c.Uruns.Where(x => x.Durum == true).ToList();
            return View(urunler);
        }


        [HttpGet]
        public ActionResult UrunEkle()
        {
            List<SelectListItem> deger1 = (from x in c.kategoris.ToList()
                                           select new SelectListItem
                                           {
                                               Text = x.KategoriAd,
                                               Value = x.Kategoriİd.ToString()
                                           }).ToList();

            ViewBag.Deger1 = deger1;

            return View();
        }
        [HttpPost]
        public ActionResult UrunEkle(Urun p)
        {
            p.Durum = true;
            c.Uruns.Add(p);
            c.SaveChanges();
            return RedirectToAction("Index");
        }
        public ActionResult UrunSil(int id)
        {
            var deger = c.Uruns.Find(id);
            deger.Durum = false;
            c.SaveChanges();
            return RedirectToAction("Index");
        }
        public ActionResult UrunGetir(int id)
        {

            List<SelectListItem> deger1 = (from x in c.kategoris.ToList()
                                           select new SelectListItem
                                           {
                                               Text = x.KategoriAd,
                                               Value = x.Kategoriİd.ToString()
                                           }).ToList();

            ViewBag.Deger1 = deger1;

            var urundegr = c.Uruns.Find(id);
            return View("UrunGetir", urundegr);
        }
        public ActionResult UrunGüncelle(Urun p)
        {
            var urn = c.Uruns.Find(p.Urunİd);
            urn.AlisFiyatı = p.AlisFiyatı;
            urn.SatisFiyatı = p.SatisFiyatı;
            urn.Kategoriid = p.Kategoriid;
            urn.Marka = p.Marka;
            urn.Stok = p.Stok;
            urn.UrunAd = p.UrunAd;
            urn.Urunİd = p.Urunİd;
            urn.UrunGorsel = p.UrunGorsel;
            c.SaveChanges();
            return RedirectToAction("Index");

        }
        public ActionResult UrunListesi() 
        {
            var degerler = c.Uruns.ToList();
            return View(degerler);

        }

    }

}