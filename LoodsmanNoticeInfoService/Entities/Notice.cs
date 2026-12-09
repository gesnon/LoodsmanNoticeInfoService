using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace LoodsmanNoticeInfoService.Entities
{
    public class Notice
    {
        public string Number { get; set; }
        public DateTime StateDate { get; set; }
        public string State { get; set; }
        public string ClientFrom { get; set; }
        public string ClientTo { get; set; }
    }
}
