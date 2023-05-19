using DocumentFormat.OpenXml.ExtendedProperties;
using Microsoft.EntityFrameworkCore;
using System.ComponentModel.DataAnnotations;
using System.ComponentModel.DataAnnotations.Schema;
using System.Data;
using System.Runtime.Intrinsics.X86;

namespace webapi.Data
{
    [Table("word")]
    public class Mrc2Model
    {
        [Key]
        public int wid { get; set; }
        public int nlet { get; set; }
        public int nphon { get; set; }
        public int nsyl { get; set; }
        public int kf_freq { get; set; }
        public int kf_ncats { get; set; }
        public int tl_freq { get; set; }
        public int brown_freq { get; set; }
        
        public int fam { get; set; }
        public int conc { get; set; }
        public int imag { get; set; }
        public int meanc { get; set; }
        public int meanp { get; set; }
        public int aoa { get; set; }

        public string tq2 { get; set; }
        public string wtype { get; set; }
        public string pdwtype { get; set; }
        public string alphasyl { get; set; }
        public string status { get; set; }
        public string var { get; set; }
        public string cap { get; set; }
        public string irreg { get; set; }
        public string word { get; set; }
        public string phon { get; set; }
        public string dphon { get; set; }
        public string stress { get; set; }
    }
}
