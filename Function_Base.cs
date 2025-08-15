//using Bentley.DgnPlatform;
using Bentley.DgnPlatformNET;
using Bentley.DgnPlatformNET.Elements;
using Bentley.GeometryNET;
using Bentley.MstnPlatformNET;
using System;
using System.Collections;
using System.Collections.Generic;
using System.IO;
using System.Linq;
using System.Runtime.Serialization.Formatters.Binary;
using System.Text;
using System.Threading.Tasks;
using System.Windows.Forms;
using static System.Windows.Forms.VisualStyles.VisualStyleElement;

namespace MultiTube
{
    class Function_Base
    {
        public static bool get_z(Element ele)
        {
            DPoint3d lowp = DPoint3d.Zero;
            DPoint3d lowh = DPoint3d.Zero;
            try
            {
                DisplayableElement display_ele = ele as DisplayableElement;
                display_ele.CalcElementRange(out DRange3d range);
                lowp = range.Low;
                lowh = range.High;
                if (lowp.Z != 0 || lowh.Z != 0)
                    return false;
                return true;
            }
            catch (Exception ex)
            {
                return false;
            }
        }

        public static string save_filepath()
        {
            string result = "";
            SaveFileDialog saveFileDialog = new SaveFileDialog();
            //打开的文件选择对话框上的标题
            saveFileDialog.Title = "请选择存储位置";
            //设置文件类型
            saveFileDialog.Filter = "*.sl(sl文件)|*.sl";
            //设置默认文件类型显示顺序
            saveFileDialog.FilterIndex = 1;
            //保存对话框是否记忆上次打开的目录
            saveFileDialog.RestoreDirectory = true;
            //按下确定选择的按钮
            if (saveFileDialog.ShowDialog() == DialogResult.OK)
            {
                //获得文件路径
                string localFilePath = saveFileDialog.FileName.ToString();
                System.IO.FileStream ft = System.IO.File.Create(localFilePath);
                ft.Close();
                result = localFilePath;
            }
            return result;
        }

        public static string get_filepath()
        {
            try
            {
                OpenFileDialog openFileDialog = new OpenFileDialog();
                // 配置对话框属性
                openFileDialog.Title = "请选择文件";
                openFileDialog.Filter = "sl文件|*.sl";
                openFileDialog.FilterIndex = 1; // 默认选中第一个过滤器
                openFileDialog.RestoreDirectory = true; // 记住最后访问的目录
                openFileDialog.Multiselect = false; // 禁止多选

                // 显示对话框并检查用户操作
                if (openFileDialog.ShowDialog() == DialogResult.OK)
                {
                    // 获取完整路径（自动处理长路径和特殊字符）
                    string selectedPath = openFileDialog.FileName;

                    // 验证文件是否存在
                    if (System.IO.File.Exists(selectedPath))
                    {
                        //Console.WriteLine($"选择的文件路径：{selectedPath}");
                        //Console.WriteLine($"文件大小：{new System.IO.FileInfo(selectedPath).Length / 1024} KB");
                        return selectedPath;
                    }
                    else
                        return "";
                }
                else
                {
                    MessageBox.Show("取消");
                    return "";
                }
            }
            catch (Exception ex)
            {
                // 捕获并处理可能的异常
                MessageBox.Show(ex.ToString());
                return "";
            }
        }
    }
}
