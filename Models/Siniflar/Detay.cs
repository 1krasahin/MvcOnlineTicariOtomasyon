using System;
using System.Collections.Generic;
using System.ComponentModel.DataAnnotations;
using System.ComponentModel.DataAnnotations.Schema;
using System.Linq;
using System.Web;

namespace StajProject.Models.Siniflar
{
    public class Detay
    {
        [Key]
        public int DetatId { get; set; }

        [Column(TypeName ="Varchar")]
        [StringLength(30)]
        public string urunAd { get; set; }

        [Column(TypeName = "Varchar")]
        [StringLength(300)]
        public string urunBilgi { get; set; }
    }
}