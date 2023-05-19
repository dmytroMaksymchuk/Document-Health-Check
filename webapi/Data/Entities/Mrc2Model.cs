using DocumentFormat.OpenXml.ExtendedProperties;
using Microsoft.EntityFrameworkCore;
using System.ComponentModel.DataAnnotations;
using System.ComponentModel.DataAnnotations.Schema;
using System.Data;
using System.Runtime.Intrinsics.X86;

namespace webapi.Data
{
    public class Mrc2Model
    {
        public int fam { get; set; }

        public int aoa { get; set; }

        public string word { get; set; }

    }
}
