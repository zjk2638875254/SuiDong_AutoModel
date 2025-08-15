using System;
using System.Collections;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using System.Windows.Forms;
using Bentley.DgnPlatformNET;
using Bentley.DgnPlatformNET.Elements;
using Bentley.GeometryNET;
using Bentley.MstnPlatformNET;
using static Bentley.DgnPlatformNET.Modify;

namespace MultiTube
{
    class Function_CutSolid
    {
        private static DgnModel dgnModel = Session.Instance.GetActiveDgnModel();
        private static double meter_rate = Session.Instance.GetActiveDgnModel().GetModelInfo().UorPerMeter;

        public static bool cut_solid(ArrayList line_list, long linestring_id, long solid_id)
        {
            try
            {
                double depth = 100;
                ElementId solid_eid = (ElementId)solid_id;
                DVector3d vec_line = new DVector3d(0, 0, 1);
                for (int i = 0; i < line_list.Count - 1; i++)
                {
                    //获取line
                    Element solid = dgnModel.FindElementById(solid_eid);
                    Convert1.ElementToBody(out SolidKernelEntity solidout, solid, true, false, false);

                    long l_id1 = Convert.ToInt64(line_list[i]);
                    LineElement line1 = (LineElement)dgnModel.FindElementById((ElementId)l_id1);
                    CurveVector line_cv1 = line1.GetCurveVector();
                    Modify.BooleanCut(ref solidout, line_cv1, CutDirectionMode.Both, CutDepthMode.All, meter_rate * depth, true, vec_line, 0);
                    Convert1.BodyToElement(out Element resultElem1, solidout, null, dgnModel);
                    //resultElem1.AddToModel();

                    long l_id2 = Convert.ToInt64(line_list[i + 1]);
                    LineElement line2 = (LineElement)dgnModel.FindElementById((ElementId)l_id2);
                    CurveVector line_cv2 = line2.GetCurveVector();
                    Modify.BooleanCut(ref solidout, line_cv2, CutDirectionMode.Both, CutDepthMode.All, meter_rate * depth, false, vec_line, 0);
                    
                    Convert1.BodyToElement(out Element resultElem, solidout, null, dgnModel);
                    resultElem.AddToModel();
                }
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
