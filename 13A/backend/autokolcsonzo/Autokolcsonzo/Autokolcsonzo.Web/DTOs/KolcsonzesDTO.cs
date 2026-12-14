using System.Reflection.Metadata.Ecma335;

namespace Autokolcsonzo.Web.DTOs
{
    public class KolcsonzesDTO
    {
       
        public Guid Guid { get; set; }

        public Guid AutoGuid { get; set; }
        public Guid UgyfelGuid { get; set; }

        public DateTime Kezdet { get; set; }
        public int Napok { get; set; }
    }
}
