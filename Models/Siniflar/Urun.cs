using StajProject.Models.Siniflar;
using System;
using System.Collections.Generic;
using System.ComponentModel.DataAnnotations;
using System.ComponentModel.DataAnnotations.Schema;
using System.Linq;
using System.Web;

namespace StajProject.Models.Siniflar
{
    public class Urun
    {
        //Veri tabanına ÜRÜN tablosu oluşturuyor
        [Key]
        public int Urunİd { get; set; }

        [Column (TypeName="Varchar")]   //Tür Belirler
        [StringLength(30)]              //Uzunluk belirler.
        public string UrunAd { get; set; }

        [Column(TypeName = "Varchar")]
        [StringLength(30)]
        public string Marka { get; set; }
        public short Stok { get; set; }
        public decimal AlisFiyatı { get; set; }
        public decimal SatisFiyatı { get; set; }
        public bool Durum { get; set; }

        [Column(TypeName = "Varchar")]
        [StringLength(250)]
        public string UrunGorsel { get; set; }
        
        public int Kategoriid { get; set; }
        //bir ürünün bir tane kategroisi olabilir.
        public virtual Kategori Kategori { get; set; }

        public ICollection<SatisHareket> satisHarekets { get; set; }
    }
}

