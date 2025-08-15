using Bentley.DgnPlatformNET.Elements;
using Bentley.GeometryNET;
using System;
using System.Collections;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace MultiTube
{
    [Serializable]
    class xyzp
    {
        public double x;
        public double y;
        public double z;
        public xyzp(double X, double Y, double Z)
        {
            this.x = X;
            this.y = Y;
            this.z = Z;
        }
    }
    [Serializable]
    class string_line
    {
        public xyzp ps;
        public xyzp pe;
        public double start_angle;
        public double sweep_angle;
        public xyzp center_p;
        public xyzp ev0;
        public xyzp ev90;
        public string line_type;
        public string_line(xyzp ps, xyzp pe, double start_angle, double sweep_angle, xyzp center_p, xyzp ev0, xyzp ev90, string line_type)
        {
            this.ps = ps;
            this.pe = pe;
            this.start_angle = start_angle;
            this.sweep_angle = sweep_angle;
            this.center_p = center_p;
            this.ev0 = ev0;
            this.ev90 = ev90;
            this.line_type = line_type;
        }
    }

    [Serializable]
    class ShapeList
    {
        public Dictionary<string, ArrayList> plist;
        public ShapeList(Dictionary<string, ArrayList> iplist)
        {
            plist = iplist;
        }
    }
}
