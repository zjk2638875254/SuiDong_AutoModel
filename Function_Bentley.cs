
using Bentley.Interop.MicroStationDGN;
using Bentley.MstnPlatformNET.InteropServices;
using Bentley.MstnPlatformNET;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using System.Windows.Forms;
using Bentley.DgnPlatformNET.Elements;

namespace MultiTube
{
    class Function_Bentley
    {
        public static bool lashen()
        {
            try
            {
                Session.Instance.Keyin("CONSTRUCT SURFACE TRACE");
                Utilities.ComApp.SetCExpressionValue("tcb->ms3DToolSettings.twoTraceSweep.alignment", 0, "SOLIDMODELING");
                Session.Instance.Keyin("CONSTRUCT SURFACE TRACEALIGN");
                Utilities.ComApp.SetCExpressionValue("tcb->ms3DToolSettings.twoTraceSweep.keepTrace", 1, "SOLIDMODELING");

                Utilities.ComApp.SetCExpressionValue("tcb->ms3DToolSettings.twoTraceSweep.mode", 0, "SOLIDMODELING");
                Utilities.ComApp.SetCExpressionValue("tcb->ms3DToolSettings.twoTraceSweep.selfRepair", 0, "SOLIDMODELING");
                Utilities.ComApp.SetCExpressionValue("tcb->ms3DToolSettings.twoTraceSweep.keepSection", 0, "SOLIDMODELING");

                return true;
            }
            catch(Exception ex)
            {
                return false;
            }
        }

        //ROTATE ACTIVEVIEW TOP 1
        public static bool top_view()
        {
            try
            {
                Session.Instance.Keyin("ROTATE ACTIVEVIEW TOP 1");
                Session.Instance.Keyin("MDL KEYIN PSELECT CHOOSE ELEMENT");
                //MDL KEYIN PSELECT CHOOSE ELEMENT
                return true;
            }
            catch (Exception ex)
            {
                return false;
            }
        }

        public static bool jianqie_solid()
        {
            try
            {
                /*
                CadInputQueue.SendCommand "CONSTRUCT CUT"
                SetCExpressionValue "s_smartFeatureSettings.m_cut.m_directionMode", 2, "SMARTFEATURE"
                SetCExpressionValue "s_smartFeatureSettings.m_cut.m_depthMode", 0, "SMARTFEATURE"
                SetCExpressionValue "s_smartFeatureSettings.m_cut.m_profileLeafMode", 0, "SMARTFEATURE"
                SetCExpressionValue "s_smartFeatureSettings.m_cut.m_useCutDirection", 0, "SMARTFEATURE"
                SetCExpressionValue "s_smartFeatureSettings.m_cut.m_useSplitSolid", 1, "SMARTFEATURE"
                */
                Session.Instance.Keyin("CONSTRUCT CUT");
                Utilities.ComApp.SetCExpressionValue("s_smartFeatureSettings.m_cut.m_directionMode", 2, "SMARTFEATURE");
                Utilities.ComApp.SetCExpressionValue("s_smartFeatureSettings.m_cut.m_depthMode", 0, "SMARTFEATURE");
                Utilities.ComApp.SetCExpressionValue("s_smartFeatureSettings.m_cut.m_profileLeafMode", 0, "SMARTFEATURE");
                Utilities.ComApp.SetCExpressionValue("s_smartFeatureSettings.m_cut.m_useCutDirection", 0, "SMARTFEATURE");
                Utilities.ComApp.SetCExpressionValue("s_smartFeatureSettings.m_cut.m_useSplitSolid", 1, "SMARTFEATURE");
                return true;
            }
            catch(Exception ex)
            {
                MessageBox.Show(ex.ToString());
                return false;
            }
        }

        public static bool excute_command(double x = 100868001.0, double y = 100868001.0, double z = 100868001.0)
        {
            try
            {
                Bentley.Interop.MicroStationDGN.Point3d P = new Bentley.Interop.MicroStationDGN.Point3d();
                P.X = x;
                P.Y = y;
                P.Z = z;
                Utilities.ComApp.CadInputQueue.SendDataPoint(ref P, Utilities.ComApp.ActiveDesignFile.Views[1], 0);
                return true;
            }
            catch(Exception ex)
            {
                return false;
            }
        }
    }
}
