using Bentley.MstnPlatformNET;
using Bentley.DgnPlatformNET;
using Bentley.DgnPlatformNET.Elements;
using Bentley.GeometryNET;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using System.Windows.Forms;

namespace MultiTube
{
    class Function_MoveShape
    {
        private static DgnModel dgnModel = Session.Instance.GetActiveDgnModel();
        public static bool move_shape(long shape_id, DPoint3d p, DVector3d vec, ref long move_id )
        {
            try
            {
                ElementId shape_eid = (ElementId)shape_id;
                Element ele = dgnModel.FindElementById(shape_eid);

                DVector3d vector_z = DVector3d.UnitZ;
                Angle angle = Angle.Zero;

                if (vec.Y < 0)
                    angle.Radians = -1.0 * Math.Acos(vec.X / Math.Sqrt(vec.X * vec.X + vec.Y * vec.Y));
                else
                    angle.Radians = Math.Acos(vec.X / Math.Sqrt(vec.X * vec.X + vec.Y * vec.Y));
                DTransform3d trans_rotate = DTransform3d.Rotation(vector_z, angle);
                TransformInfo transform_rotate = new TransformInfo(trans_rotate);
                ele.ApplyTransform(transform_rotate);

                DTransform3d trans_move = DTransform3d.FromTranslation(p);
                TransformInfo transform_move = new TransformInfo(trans_move);
                ele.ApplyTransform(transform_move);

                ele.AddToModel();
                ElementId move_eid = ele.ElementId;
                move_id = move_eid;
                return true;
            }
            catch(Exception ex)
            {
                return false;
            }
        }

        public static bool get_start_end(ComplexStringElement csl, ref DPoint3d ps, ref DPoint3d pe, ref DVector3d vs, ref DVector3d ve)
        {
            try
            {
                CurveVector cv = csl.GetCurveVector();
                int max_id = cv.Count() - 1;
                int min_id = 0;
                CurvePrimitive cp_min = cv.GetAt(min_id);
                CurvePrimitive cp_max = cv.GetAt(max_id);
                DPoint3d p_min_e = DPoint3d.Zero;
                DPoint3d p_max_s = DPoint3d.Zero;

                DVector3d v_min_e = new DVector3d(0, 0, 0);
                DVector3d v_max_s = new DVector3d(0, 0, 0);
                if (!analyse_cp(cp_min, ref ps, ref p_min_e, ref vs, ref v_min_e))
                    return false;
                if (!analyse_cp(cp_max, ref p_max_s, ref pe, ref v_max_s, ref ve))
                    return false;
                return true;
            }
            catch(Exception ex)
            {
                MessageBox.Show(ex.ToString());
                return false;
            }
        }

        private static bool analyse_cp(CurvePrimitive cp, ref DPoint3d ps, ref DPoint3d pe, ref DVector3d vs, ref DVector3d ve)
        {
            try
            {
                cp.GetStartEnd(out ps, out pe);
                DSegment3d seg = new DSegment3d(DPoint3d.Zero, DPoint3d.UnitX);
                DPoint3d center = DPoint3d.Zero;
                DVector3d v0 = new DVector3d(1, 0, 0);
                DVector3d v90 = new DVector3d(0, 1, 0);
                DEllipse3d ell = new DEllipse3d(center, v0, v90);
                if (cp.TryGetLine(out seg))
                {
                    vs.X = pe.X - ps.X;
                    vs.Y = pe.Y - ps.Y;
                    vs.Z = 0;
                    ve.X = pe.X - ps.X;
                    ve.Y = pe.Y - ps.Y;
                    ve.Z = 0;
                }
                else if (cp.TryGetArc(out ell))
                {
                    Angle start_angle = ell.StartAngle;
                    Angle sweep_angle = ell.SweepAngle;
                    Angle end_angle = start_angle + sweep_angle;
                    DVector3d ev0 = ell.Vector0;
                    DVector3d ev90 = ell.Vector90;

                    vs.X = ev0.X * start_angle.Cos + ev90.X * start_angle.Sin;
                    vs.Y = ev0.Y * start_angle.Cos + ev90.Y * start_angle.Sin;
                    vs.Z = 0;
                    ve.X = ev0.X * end_angle.Cos + ev90.X * end_angle.Sin;
                    ve.Y = ev0.Y * end_angle.Cos + ev90.Y * end_angle.Sin;
                    ve.Z = 0;
                }
                if (!convert_xy(ref vs))
                    return false;
                if (!convert_xy(ref ve))
                    return false;
                return true;
            }
            catch (Exception ex)
            {
                return false;
            }
        }

        private static bool convert_xy(ref DVector3d v)
        {
            try
            {
                double mod = Math.Sqrt(v.X * v.X + v.Y * v.Y);
                double x = v.X;
                double y = v.Y;
                v.X = -1.0 * y / mod;
                v.Y = x / mod;
                return true;
            }
            catch(Exception ex)
            {
                MessageBox.Show(ex.ToString());
                return false;
            }
        }
    }
}
