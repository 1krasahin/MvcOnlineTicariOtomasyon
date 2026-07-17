using StajProject.Models.Siniflar;
using System;
using System.Collections.Generic;
using System.ComponentModel.DataAnnotations;
using System.ComponentModel.DataAnnotations.Schema;
using System.Linq;
using System.Web;

namespace StajProject.Models.Siniflar
{
    public class FaturaKalem
    {
        //Veri tabanına FATURAKALEM tablosu oluşturuyor
        [Key]
        public int Farutakalemİd { get; set; }

        [Column(TypeName = "Varchar")]   
        [StringLength(300)]
        public string Aciklama { get; set; }
        public int Miktar { get; set; }
        public decimal BirimFiyat { get; set; }
        public decimal Tutar { get; set; }
        
        //her faturakaleminin birden fazla faturası olabilir
        public Faturalar Faturalar { get; set; }

    }
}
