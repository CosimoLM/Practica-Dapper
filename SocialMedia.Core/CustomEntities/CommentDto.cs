using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace SocialMedia.Infrastructure.DTOs
{
    public class CommentDto
    {
        public int IdComment { get; set; }
        public string CommentDescription { get; set; }
        public string FirstName { get; set; }
        public string LastName { get; set; }
    }
}
