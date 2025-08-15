using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using System.Windows.Forms;

namespace MultiTube
{
    class Commands
    {
        public static void OutputSuccess(string unparsed)
        {
            MessageBox.Show("Success");
        }

        public static void AddShape(string unparsed)
        {
            Form_AddShape fa = new Form_AddShape();
            fa.Show();
        }

        public static void SetShape(string unparsed)
        {
            Form_MakeTube fmt = new Form_MakeTube();
            fmt.Show();
        }
    }
}
