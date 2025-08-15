using Bentley.DgnPlatformNET;
using Bentley.DgnPlatformNET.Elements;
using Bentley.GeometryNET;
using Bentley.MstnPlatformNET;
using System;
using System.Collections;
using System.Collections.Generic;
using System.ComponentModel;
using System.Data;
using System.Drawing;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using System.Windows.Forms;

namespace MultiTube
{
    public partial class Form_MakeTube: Form
    {
        Dictionary<string, ArrayList> dics = new Dictionary<string, ArrayList> { };
        private static double meter_rate = Session.Instance.GetActiveDgnModel().GetModelInfo().UorPerMeter;
        public Form_MakeTube()
        {
            InitializeComponent();
        }

        private void MakeModels_Click(object sender, EventArgs e)
        {
            try
            {
                double start_height = Convert.ToDouble(BeginHigh.Value);
                double end_height = Convert.ToDouble(EndHigh.Value);
                double len = Convert.ToDouble(SingleLength.Value);
                double width = Convert.ToDouble(CutWidth.Value);
                ElementAgenda agenda = new ElementAgenda();
                SelectionSetManager.BuildAgenda(ref agenda);
                ComplexStringElement ls = (ComplexStringElement)agenda.GetEntry(0);
                ElementId ls_eid = ls.ElementId;
                long ls_id = (long)ls_eid;

                Element solid = agenda.GetEntry(1);
                ElementId solid_eid = solid.ElementId;
                long solid_id = (long)solid_eid;

                ArrayList line_lists = new ArrayList();
                Function_Tube.make_model(ls, len, width, ref line_lists);

                Function_CutSolid.cut_solid(line_lists, ls_id, solid_id);
            }
            catch(Exception ex)
            {
                MessageBox.Show(ex.ToString());
                return;
            }
        }

        private void Form_MakeTube_Load(object sender, EventArgs e)
        {
            try
            {
                string sl_path = Function_Base.get_filepath();
                Dictionary<string, ArrayList> slc = BinarySerializer.LoadFromBinaryFile<Dictionary<string, ArrayList>>(sl_path);
                if (slc == null)
                {
                    dics = new Dictionary<string, ArrayList> { };
                    return;
                }
                foreach (string s in slc.Keys)
                    ShapeType.Items.Add(s);
                dics = slc;
            }
            catch(Exception ex)
            {
                return;
            }
        }

        private void SetShape_Click(object sender, EventArgs e)
        {
            try
            {
                ElementAgenda agenda = new ElementAgenda();
                SelectionSetManager.BuildAgenda(ref agenda);
                if(agenda.GetCount() != 1 || agenda.GetEntry(0).ElementType != MSElementType.ComplexString)
                {
                    MessageBox.Show("请选择一条由圆弧和线段构成的复杂线");
                    return;
                }
                ComplexStringElement ls = (ComplexStringElement)agenda.GetEntry(0);
                double hs = Convert.ToDouble(BeginHigh.Value) * meter_rate;
                double he = Convert.ToDouble(EndHigh.Value) * meter_rate;

                string type_name = ShapeType.SelectedItem.ToString();
                long shape_id1 = -1, shape_id2 = -1;
                if (dics.Keys.Contains(type_name))
                {
                    Function_ShapeData.build_shape(dics[type_name], ref shape_id1);
                    Function_ShapeData.build_shape(dics[type_name], ref shape_id2);
                }
                DPoint3d ps = DPoint3d.Zero;
                DPoint3d pe = DPoint3d.Zero;
                DVector3d vs = new DVector3d(0, 0, 0);
                DVector3d ve = new DVector3d(0, 0, 0);
                Function_MoveShape.get_start_end(ls, ref ps, ref pe, ref vs, ref ve);
                ps.Z = hs;
                pe.Z = he;
                long move_shape_id1 = 0, move_shape_id2 = 0;
                if (shape_id1 != -1 && shape_id2 != -1)
                {
                    Function_MoveShape.move_shape(shape_id1, ps, vs, ref move_shape_id1);
                    Function_MoveShape.move_shape(shape_id2, pe, ve, ref move_shape_id2);
                }
            }
            catch(Exception ex)
            {
                MessageBox.Show(ex.ToString());
            }
        }
    }
}
