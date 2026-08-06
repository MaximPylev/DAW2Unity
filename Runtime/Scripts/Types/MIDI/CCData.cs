using System.Collections.Generic;

namespace DAW2UNITY
{
    public class CCData
    {
        public Dictionary<int, int> data;

        public CCData()
        {
            data = new Dictionary<int, int>();
        }

        public CCData(Dictionary<int, int> data)
        {
            this.data = data;
        }
    }
}
