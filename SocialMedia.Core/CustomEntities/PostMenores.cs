using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace SocialMedia.Core.CustomEntities
{
    public class PostMenores
    {
        public int IdPost { get; set; }
        public string PostDescription { get; set; } = string.Empty;
        public int CantidadComentariosMenores { get; set; }
    }
}
