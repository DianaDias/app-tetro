using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Text.Json.Serialization;
using System.Threading.Tasks;

namespace TheatricalPlayersRefactoringKata.Application.Common.Util.Dto
{
    public class CalculateDto
    {
        public string Customer { get; set; }
        public string PlayName { get; set; }
        public string Gender { get; set; }
        public int Lines { get; set; }
        public int Audience { get; set; }
        public int ThisAmount { get; set; }
        public int VolumeCredits { get; set; }

    }
}
