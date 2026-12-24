using StajProject.Models.Siniflar;
using System;
using System.Collections.Generic;
using System.ComponentModel.DataAnnotations;
using System.ComponentModel.DataAnnotations.Schema;
using System.Linq;
using System.Web;

namespace StajProject.Models.Siniflar
{
    public class Faturalar
    {
        //Veri tabanına FATURA tablosu oluşturuyor
        [Key]
        public int Faturaİd { get; set; }

        [Column(TypeName = "Varchar")]   
        [StringLength(6)]
        public string FaturaSeriNo { get; set; }

        [Column(TypeName = "Varchar")] 
        [StringLength(6)] 
        public string FaturaSıraNo { get; set; }


        [Column(TypeName = "char")]
        [StringLength(5)]
        public string Tarih { get; set; }
        public DateTime Saat { get; set; }

        [Column(TypeName = "Varchar")]  
        [StringLength(60)]
        public string VergiDairesi { get; set; }

        [Column(TypeName = "Varchar")]
        [StringLength(30)]
        public string TeslimEden { get; set; }

        [Column(TypeName = "Varchar")]
        [StringLength(30)] 
        public string TeslimAlan { get; set; }

        public decimal toplamTutar { get; set; }

        //her fatura bir faturakalemine sahiptir.
        public ICollection<FaturaKalem> FaturaKalems { get; set; }
    }
}
