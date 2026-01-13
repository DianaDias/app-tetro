using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace TheatricalPlayersRefactoringKata.Application.Common.Util.Dto
{
    public class PlayDto
    {
        public int Id { get; set; }
        public string PlayName { get; set; }
        public int Lines { get; set; }
        public int GenderId { get; set; }
        public int CustomerId { get; set; }
        public DateTime CreatedAt { get; set; }

    }
}
