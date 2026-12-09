using LoodsmanNoticeInfoService.Entities;
using System;
using System.Collections.Generic;
using System.IO;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace LoodsmanNoticeInfoService.Application.Interfaces
{
    public interface IFileService
    {        
        Task GetAllFiles(List<string> resultList);

        Task <List<InputFile>> GetAllFiles();
    }
}
