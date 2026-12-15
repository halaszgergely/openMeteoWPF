using System.Collections.Generic;

namespace openMeteoWPF.Model
{
    public class sun
    {
        public SunDaily daily { get; set; }

        public sun(SunDaily daily)
        {
            this.daily = daily;
        }
    }

    public class SunDaily
    {
        public List<string> time { get; set; }
        public List<string> sunrise { get; set; }
        public List<string> sunset { get; set; }
    }
}