using StajProject.Models.Siniflar;
using System;
using System.Collections.Generic;
using System.ComponentModel.DataAnnotations;
using System.ComponentModel.DataAnnotations.Schema;
using System.Linq;
using System.Web;

namespace StajProject.Models.Siniflar
{
    public class Departman
    {
        //Veri tabanına DEPARTMAN tablosu oluşturuyor
        [Key]
        public int Departmanİd { get; set; }

        [Column(TypeName = "Varchar")]   
        [StringLength(30)]
        public string DepartmanAd { get; set; }

        public bool Durum { get; set; }
        public ICollection<Personel> Personels { get; set; }
    }
}
