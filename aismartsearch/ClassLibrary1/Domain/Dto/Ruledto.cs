using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace ClassLibrary1.Domain.Dto
{
    public class Ruledto
    {
        public int Id { get; set; }
        public string EmpireId { get; set; }
        public string Name { get; set; }
        public string Description { get; set; }
        public string satus { get; set; }

        public string RecommendedCapability { get; set; }
        public string Portfolio { get; set; }
    }
}
