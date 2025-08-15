using Bentley.DgnPlatformNET;
using Bentley.DgnPlatformNET.Elements;
using Bentley.GeometryNET;
using Bentley.MstnPlatformNET;
using System;
using System.Collections;
using System.Collections.Generic;
using System.Drawing;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using System.Windows.Forms;

namespace MultiTube
{
    class Function_ShapeData
    {
        private static DgnModel dgnModel = Session.Instance.GetActiveDgnModel();

        public static bool add_shape_already(string shape_name)
        {
            try
            {
                ElementAgenda agenda = new ElementAgenda();
                SelectionSetManager.BuildAgenda(ref agenda);
                if (agenda.GetCount() != 1)
                {
                    MessageBox.Show("请选择一个元素！！" + agenda.GetCount().ToString());
                    return false;
                }
                if (agenda.GetEntry(0).ElementType != MSElementType.ComplexString)
                {
                    MessageBox.Show("请选择类型为复杂线的元素！！" + agenda.GetEntry(0).ElementType.ToString());
                    return false;
                }
                if (!Function_Base.get_z(agenda.GetEntry(0)))
                {
                    MessageBox.Show("请选择在XoY平面上，z值为0的元素！！");
                    return false;
                }
                ComplexStringElement cse = (ComplexStringElement)agenda.GetEntry(0);
                //写入
                string sl_path = Function_Base.get_filepath();
                Dictionary<string, ArrayList> sl_c = BinarySerializer.LoadFromBinaryFile<Dictionary<string, ArrayList>>(sl_path);
                if (sl_c == null)
                {
                    sl_c = new Dictionary<string, ArrayList> { };
                    ArrayList cse_array = new ArrayList();
                    if (analyse_shape(cse, ref cse_array))
                    {
                        sl_c[shape_name] = cse_array;
                    }
                    else
                    {
                        MessageBox.Show("请检查复杂线是否只包含标准圆弧和线");
                        return false;
                    }
                }
                else if (sl_c.Keys.Contains(shape_name))
                {
                    MessageBox.Show("已存在同名截面");
                    return false;
                }
                else
                {
                    ArrayList cse_array = new ArrayList();
                    if (analyse_shape(cse, ref cse_array))
                        sl_c[shape_name] = cse_array;
                    else
                    {
                        MessageBox.Show("请检查复杂线是否只包含标准圆弧和线");
                        return false;
                    }
                }
                BinarySerializer.SaveToBinaryFile(sl_path, sl_c);
                MessageBox.Show("已存储");
                return true;
            }
            catch(Exception ex)
            {
                MessageBox.Show(ex.ToString());
                return false;
            }
        }

        public static bool add_shape_new(string shape_name)
        {
            try
            {
                ElementAgenda agenda = new ElementAgenda();
                SelectionSetManager.BuildAgenda(ref agenda);
                if (agenda.GetCount() != 1)
                {
                    MessageBox.Show("请选择一个元素！！" + agenda.GetCount().ToString());
                    return false;
                }
                if (agenda.GetEntry(0).ElementType != MSElementType.ComplexString)
                {
                    MessageBox.Show("请选择类型为复杂线的元素！！" + agenda.GetEntry(0).ElementType.ToString());
                    return false;
                }
                if (!Function_Base.get_z(agenda.GetEntry(0)))
                {
                    MessageBox.Show("请选择在XoY平面上，z值为0的元素！！");
                    return false;
                }
                ComplexStringElement cse = (ComplexStringElement)agenda.GetEntry(0);
                //写入
                string sl_path = Function_Base.save_filepath();
                Dictionary<string, ArrayList> sl_c = BinarySerializer.LoadFromBinaryFile<Dictionary<string, ArrayList>>(sl_path);
                if (sl_c == null)
                {
                    sl_c = new Dictionary<string, ArrayList> { };
                    ArrayList cse_array = new ArrayList();
                    if (analyse_shape(cse, ref cse_array))
                    {
                        sl_c[shape_name] = cse_array;
                    }
                    else
                    {
                        MessageBox.Show("请检查复杂线是否只包含标准圆弧和线");
                        return false;
                    }
                }
                else if (sl_c.Keys.Contains(shape_name))
                {
                    MessageBox.Show("已存在同名截面");
                    return false;
                }
                else
                {
                    ArrayList cse_array = new ArrayList();
                    if (analyse_shape(cse, ref cse_array))
                        sl_c[shape_name] = cse_array;
                    else
                    {
                        MessageBox.Show("请检查复杂线是否只包含标准圆弧和线");
                        return false;
                    }
                }
                BinarySerializer.SaveToBinaryFile(sl_path, sl_c);
                MessageBox.Show("已存储");
                return true;
            }
            catch (Exception ex)
            {
                MessageBox.Show(ex.ToString());
                return false;
            }
        }

        private static bool analyse_shape(ComplexStringElement ele, ref ArrayList plist)
        {
            try
            {
                CurveVector cv = ele.GetCurveVector();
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
                        xyzp xyzps = new xyzp(ps.X, ps.Y, ps.Z);
                        xyzp xyzpe = new xyzp(pe.X, pe.Y, pe.Z);
                        string_line sl = new string_line(xyzps, xyzpe, 0, 0, xyzps, xyzps, xyzps, "line");
                        plist.Add(sl);
                    }
                    else if (cp.TryGetArc(out ell))
                    {
                        Angle start_angle = ell.StartAngle;
                        Angle sweep_angle = ell.SweepAngle;
                        DPoint3d center_p = ell.Center;
                        DVector3d ev0 = ell.Vector0;
                        DVector3d ev90 = ell.Vector90;

                        double start_a = start_angle.Radians;
                        double sweep_a = sweep_angle.Radians;
                        xyzp xyzpc = new xyzp(center_p.X, center_p.Y, center_p.Z);
                        xyzp xyzpev0 = new xyzp(ev0.X, ev0.Y, ev0.Z);
                        xyzp xyzpev90 = new xyzp(ev90.X, ev90.Y, ev90.Z);
                        string_line sa = new string_line(xyzpc, xyzpc, start_a, sweep_a, xyzpc, xyzpev0, xyzpev90, "arc");
                        plist.Add(sa);
                    }
                    else
                        return false;
                }
                return true;
            }
            catch (Exception ex)
            {
                MessageBox.Show(ex.ToString());
                return false;
            }
        }

        public static bool build_shape(ArrayList plist, ref long shape_id)
        {
            try
            {
                ComplexShapeElement complexShape = new ComplexShapeElement(dgnModel, null);
                for (int i = 0; i < plist.Count; i++)
                {
                    string_line sl = (string_line)plist[i];
                    if (sl.line_type == "line")
                    {
                        DPoint3d p1 = new DPoint3d(sl.ps.x, sl.ps.y, sl.ps.z);
                        DPoint3d p2 = new DPoint3d(sl.pe.x, sl.pe.y, sl.pe.z);
                        DSegment3d seg = new DSegment3d(p1, p2);
                        LineElement line = new LineElement(dgnModel, null, seg);
                        complexShape.AddComponentElement(line);
                    }
                    else if (sl.line_type == "arc")
                    {
                        DPoint3d center = new DPoint3d(sl.center_p.x, sl.center_p.y, sl.center_p.z);
                        DVector3d v0 = new DVector3d(sl.ev0.x, sl.ev0.y, sl.ev0.z);
                        DVector3d v90 = new DVector3d(sl.ev90.x, sl.ev90.y, sl.ev90.z);
                        Angle start_angle = Angle.Zero;
                        start_angle.Radians = sl.start_angle;
                        Angle sweep_angle = Angle.Zero;
                        sweep_angle.Radians = sl.sweep_angle;
                        DEllipse3d elli = new DEllipse3d(center, v0, v90, start_angle, sweep_angle);
                        ArcElement arc = new ArcElement(dgnModel, null, elli);
                        complexShape.AddComponentElement(arc);
                    }
                }
                complexShape.AddComponentComplete();

                DVector3d vector_y = DVector3d.UnitX;
                Angle angle = Angle.Zero;
                angle.Degrees = 90;
                DTransform3d trans_rotate = DTransform3d.Rotation(vector_y, angle);
                TransformInfo transform_rotate = new TransformInfo(trans_rotate);
                complexShape.ApplyTransform(transform_rotate);

                complexShape.AddToModel();
                ElementId s_id = complexShape.ElementId;
                shape_id = (long)s_id;
                return true;
            }
            catch (Exception ex)
            {
                MessageBox.Show(ex.ToString());
                return false;
            }
        }
    }
}
