using Bentley.DgnPlatformNET;
using Bentley.DgnPlatformNET.Elements;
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
    public partial class Form_AddShape: Form
    {
        public Form_AddShape()
        {
            InitializeComponent();
        }

        private void MessageWord_Click(object sender, EventArgs e)
        {

        }

        private void AddShapeAlready_Click(object sender, EventArgs e)
        {
            string shape_name = ShapeName.Text;
            if (!Function_ShapeData.add_shape_already(shape_name))
            {
                MessageBox.Show("存储失败！");
            }
            else
            {
                MessageBox.Show("已存储");
            }
        }

        private void AddShapeNew_Click(object sender, EventArgs e)
        {
            string shape_name = ShapeName.Text;
            if (!Function_ShapeData.add_shape_new(shape_name))
            {
                MessageBox.Show("存储失败！");
            }
            else
            {
                MessageBox.Show("已存储");
            }
        }
    }
}
