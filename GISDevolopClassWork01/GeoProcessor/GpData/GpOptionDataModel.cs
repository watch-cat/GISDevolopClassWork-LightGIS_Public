using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace GISDevolopClassWork01
{
    public class GpOptionDataModel
    {
        public string Description { get; set; }
        public string ParamString { get; set; }

        public GpOptionDataModel(string description, string paramString)
        {
            Description = description;
            ParamString = paramString;
        }
    }
}
