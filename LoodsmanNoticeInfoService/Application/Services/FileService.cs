using LoodsmanNoticeInfoService.Application.Interfaces;
using LoodsmanNoticeInfoService.Entities;
using System;
using System.Collections.Generic;
using System.IO;
using System.Linq;
using System.Net;
using System.Text;
using System.Threading.Tasks;

namespace LoodsmanNoticeInfoService.Application.Services
{
    internal class FileService:IFileService
    {
        string TrackingFilesPath = @"C:\Users\SPankratov\Desktop\TrackingFiles";

        public async Task<List<string>> GetAllFiles()
        {
            List<string> result = new List<string>();

            DirectoryInfo directoryInfo = new DirectoryInfo($@"{TrackingFilesPath}");

            var files = directoryInfo.GetFiles();
            if (files.Count() != 0)
            {
                foreach (var file in files)
                {
                    result.Add(file.FullName);
                }
            }

            return result;
        }

        public async Task GetAllFiles(List<string> resultList)
        {
            List<string> result = new List<string>();

            DirectoryInfo directoryInfo = new DirectoryInfo($@"{TrackingFilesPath}");

            var files = directoryInfo.GetFiles();
            if (files.Count() != 0)
            {
                foreach (var file in files)
                {
                    result.Add(file.FullName);
                }
            }


            if (result.Count != 0)
            {
                resultList.AddRange(result);
            }

        }

        Task<List<InputFile>> IFileService.GetAllFiles()
            
        {
            return null;
            List<InputFile> result = new List<InputFile>();

            DirectoryInfo directoryInfo = new DirectoryInfo(TrackingFilesPath);

            var files = directoryInfo.GetFiles();

            foreach (var fls in files)
            {
                string filePath = fls.FullName;
                string fileExtention = fls.Extension;
                string fileName = fls.Name.Remove(fls.Name.Length - fileExtention.Length, fileExtention.Length);

                result.Add(new InputFile { Path = filePath, Extention = fileExtention, Name = fileName, PathWithoutName = TrackingFilesPath});
            }
        }
    }
}
