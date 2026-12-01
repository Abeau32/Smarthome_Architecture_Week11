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

        public void Load()
        {
            List<SmartDevice> devices = new List<SmartDevice>();
            string[] lines = File.ReadAllLines(filepath);

            foreach (string line in lines)
            {
                devices
                devices.Add(FromCsv(line));
            }
        }

        private SmartDevice FromCsv(string line)
        {
            string[] parts = line.Split(',');

            string type = parts[0];
            int id = int.Parse(parts[1]);
            string name = parts[2];
            bool on = bool.Parse(parts[3]);

            switch ()
            {
                case "Light":
                    double brightness = double.Parse(parts[4]);
                    string color = parts[5];
                    return new SmartLight(brightness, color, id, name, on);
                case "Speaker":
                    int volume = int.Parse(parts[4]);
                    bool playing = bool.Parse(parts[5]);
                    return new SmartSpeaker(volume, id, name, on);
            }
        }



    }

}
