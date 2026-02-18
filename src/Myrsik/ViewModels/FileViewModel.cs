using System;
using System.Collections.Generic;
using System.Linq;
using System.Threading.Tasks;

namespace Myrsik.ViewModels
{
    public class FileViewModel: BaseViewModel
    {
        public string FileName { get; set; }

        public int Order { get; set; }

        public string PreviewPath { get; set; }

        public string Path { get; set; }

        public string SharePath { get; set; }
    }
}
