using StajProject.Models.Siniflar;
using System;
using System.Collections.Generic;
using System.ComponentModel.DataAnnotations;
using System.ComponentModel.DataAnnotations.Schema;
using System.Linq;
using System.Web;

namespace StajProject.Models.Siniflar
{
    public class Kategori
    {
        //Veri tabanına KATEGORİ tablosu oluşturuyor
     //tablo adı Kategori - özellikler id ve ad 

        [Key]
        public int Kategoriİd { get; set; }

        [Column(TypeName = "Varchar")]
        [StringLength(30)]
        public string KategoriAd { get; set; }

        //ıCollection=interfacedir.
        //iki sınıfı birarada tutacak olan koleksiyondur. 
        //Her kategoride birden fazla ürün olabilir
        public ICollection<Urun> Uruns { get; set; }
    }
}