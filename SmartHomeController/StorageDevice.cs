using System;
using System.Collections.Generic;
using System.Text;

namespace SmartHomeController
{
    public class StorageDevice
    {
        private string filepath;

        public string Filepath
        {
            get { return filepath; }
            set { filepath = value; }
        }
        // Constructor
        public DeviceStorage(string csv_filepath)
        {
            this.Filepath = csv_filepath;
        }

        public bool FileExists()
        {
            return File.Exists(filepath);
        }

    }

}
