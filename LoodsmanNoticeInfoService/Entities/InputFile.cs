using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace LoodsmanNoticeInfoService.Entities
{
    public class InputFile
    {
        public string Name { get; set; }
        public string Extention { get; set; }
        public string Path { get; set; }
        public string PathWithoutName { get; set; }
        public string Content { get; set; }
    }
}
