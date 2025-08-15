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

namespace MultiTube
{
    class Function_MakeLine
    {
        private static DgnModel dgnModel = Session.Instance.GetActiveDgnModel();
        private static double meter_rate = Session.Instance.GetActiveDgnModel().GetModelInfo().UorPerMeter;
        private static double z_height = 0;
        public static bool cut_line(DPoint3d ps, DPoint3d pe, double len, double line_width, ref ArrayList e_id)
        {
            try
            {
                DVector3d vl = new DVector3d(pe.X - ps.X, pe.Y - ps.Y, 0);
                double mod_vl = Math.Sqrt(vl.X * vl.X + vl.Y * vl.Y);
                vl.X = vl.X / mod_vl;
                vl.Y = vl.Y / mod_vl;
                double x_location = ps.X;
                double y_location = ps.Y;
                double move_len = 0;
                while (move_len < mod_vl)
                {
                    DPoint3d p1 = new DPoint3d(x_location - vl.Y * line_width / 2.0, y_location + vl.X * line_width / 2.0, z_height);
                    DPoint3d p2 = new DPoint3d(x_location + vl.Y * line_width / 2.0, y_location - vl.X * line_width / 2.0, z_height);
                    DSegment3d seg = new DSegment3d(p1, p2);
                    LineElement line = new LineElement(dgnModel, null, seg);
                    line.AddToModel();
                    ElementId line_id = line.ElementId;
                    e_id.Add((long)line_id);
                    x_location += vl.X * len;
                    y_location += vl.Y * len;
                    move_len += len;
                }
                return true;
            }
            catch (Exception ex)
            {
                return false;
            }
        }

        public static bool cut_arc(Angle start, Angle sweep, DPoint3d ce, DVector3d v0, DVector3d v90, double len, double width, ref ArrayList e_id)
        {
            try
            {
                //MessageBox.Show(start.Radians.ToString() + "***" + sweep.Radians.ToString());
                //0.77,-0.77
                double mod0 = Math.Sqrt(v0.X * v0.X + v0.Y * v0.Y + v0.Z * v0.Z);
                double mod90 = Math.Sqrt(v90.X * v90.X + v90.Y * v90.Y + v90.Z * v90.Z);
                if (Math.Abs(mod0 - mod90) > 10)
                    return false;
                double single_angle = len / mod0;//弧度制
                double angle = 0;
                if (sweep.Radians > 0)
                {
                    while (angle < sweep.Radians)
                    {
                        double r_angle = start.Radians + angle;
                        DVector3d vr = new DVector3d(v0.X * Math.Cos(r_angle) + v90.X * Math.Sin(r_angle), v0.Y * Math.Cos(r_angle) + v90.Y * Math.Sin(r_angle), 0);
                        double mod_vr = Math.Sqrt(vr.X * vr.X + vr.Y * vr.Y);
                        vr.X = vr.X / mod_vr;
                        vr.Y = vr.Y / mod_vr;
                        DPoint3d ps = new DPoint3d(ce.X + vr.X * (mod0 - width / 2.0), ce.Y + vr.Y * (mod0 - width / 2.0), z_height);
                        DPoint3d pe = new DPoint3d(ce.X + vr.X * (mod0 + width / 2.0), ce.Y + vr.Y * (mod0 + width / 2.0), z_height);
                        DSegment3d seg = new DSegment3d(ps, pe);
                        LineElement line = new LineElement(dgnModel, null, seg);
                        line.AddToModel();
                        ElementId line_id = line.ElementId;
                        e_id.Add((long)line_id);
                        angle += single_angle;
                    }
                }
                else
                {
                    while (angle > sweep.Radians)
                    {
                        double r_angle = start.Radians + angle;
                        //MessageBox.Show(r_angle.ToString());
                        DVector3d vr = new DVector3d(v0.X * Math.Cos(r_angle) + v90.X * Math.Sin(r_angle), v0.Y * Math.Cos(r_angle) + v90.Y * Math.Sin(r_angle), 0);
                        double mod_vr = Math.Sqrt(vr.X * vr.X + vr.Y * vr.Y);
                        vr.X = vr.X / mod_vr;
                        vr.Y = vr.Y / mod_vr;
                        DPoint3d ps = new DPoint3d(ce.X + vr.X * (mod0 - width / 2.0), ce.Y + vr.Y * (mod0 - width / 2.0), 0);
                        DPoint3d pe = new DPoint3d(ce.X + vr.X * (mod0 + width / 2.0), ce.Y + vr.Y * (mod0 + width / 2.0), 0);
                        DSegment3d seg = new DSegment3d(ps, pe);
                        LineElement line = new LineElement(dgnModel, null, seg);
                        line.AddToModel();
                        angle -= single_angle;
                    }
                }
                return true;
            }
            catch (Exception ex)
            {
                return false;
            }
        }

    }
}
