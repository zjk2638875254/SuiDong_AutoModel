using Bentley.DgnPlatformNET;
using Bentley.DgnPlatformNET.Elements;
using Bentley.GeometryNET;
using Bentley.MstnPlatformNET;
using System;
using System.Collections;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using System.Windows.Forms;

namespace MultiTube
{
    class Function_Tube
    {
        private static DgnModel dgnModel = Session.Instance.GetActiveDgnModel();
        private static double meter_rate = Session.Instance.GetActiveDgnModel().GetModelInfo().UorPerMeter;
        private static bool vertical(DVector3d v1, DVector3d v2, ref DVector3d v3, ref Angle angle)
        {
            try
            {
                if (v1.X == v2.X && v1.Y == v2.Y)
                {
                    v3.X = v1.X; v3.Y = v1.Y; v3.Z = v1.Z;
                    angle = Angle.Zero;
                    return true;
                }
                v3.X = v1.Y * v2.Z - v2.Y * v1.Z;
                v3.Y = v2.X * v1.Z - v1.X * v2.Z;
                v3.Z = v1.X * v2.Y - v2.X * v1.Y;
                double angle_d = Math.Acos(Math.Sqrt(v1.X * v2.X + v1.Y * v2.Y + v1.Z * v2.Z) / mode_vec(v1) / mode_vec(v2)) / Math.PI;
                angle = Angle.PI * angle_d;
                return true;
            }
            catch(Exception ex)
            {
                MessageBox.Show(ex.ToString());
                return false;
            }
        }

        private static double mode_vec(DVector3d v)
        {
            return Math.Sqrt(v.X * v.X + v.Y * v.Y + v.Z * v.Z);
        }

        public static void make_model(ComplexStringElement cse, double len, double width, ref ArrayList id_list)
        {
            try
            {
                CurveVector cv = cse.GetCurveVector();
                for (int i = 0; i < cv.Count; i++)
                {
                    CurvePrimitive cp = cv.GetAt(i);
                    DSegment3d seg = new DSegment3d(DPoint3d.Zero, DPoint3d.UnitX);
                    DPoint3d center = DPoint3d.Zero;
                    DVector3d v0 = new DVector3d(1, 0, 0);
                    DVector3d v90 = new DVector3d(0, 1, 0);
                    DEllipse3d ell = new DEllipse3d(center, v0, v90);
                    if (cp.TryGetLine(out seg))
                    {
                        DPoint3d ps = seg.StartPoint;
                        DPoint3d pe = seg.EndPoint;
                        Function_MakeLine.cut_line(ps, pe, len * meter_rate, width * meter_rate, ref id_list);
                    }
                    else if(cp.TryGetArc(out ell))
                    {
                        Angle start_angle = ell.StartAngle;
                        Angle sweep_angle = ell.SweepAngle;
                        DPoint3d center_p = ell.Center;
                        DVector3d ev0 = ell.Vector0;
                        DVector3d ev90 = ell.Vector90;
                        Function_MakeLine.cut_arc(start_angle, sweep_angle, center_p, ev0, ev90, len * meter_rate, width * meter_rate, ref id_list);
                    }
                }
            }
            catch(Exception ex)
            {
                MessageBox.Show(ex.ToString());
            }

        }

        public static void surfance_model(ComplexShapeElement shape, double hs, double he, ComplexStringElement complex_line, ref ElementId e_id)
        {

        }
    }
}
