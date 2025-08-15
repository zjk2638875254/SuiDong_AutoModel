using System;
using System.Collections.Generic;
using System.IO;
using System.Linq;
using System.Runtime.Serialization.Formatters.Binary;
using System.Text;
using System.Threading.Tasks;
using System.Windows.Forms;

namespace MultiTube
{
    class BinarySerializer
    {
        // 序列化对象到二进制文件
        public static void SaveToBinaryFile<T>(string filePath, T obj)
        {
            try
            {
                using (FileStream fs = new FileStream(filePath, FileMode.Create))
                {
                    BinaryFormatter formatter = new BinaryFormatter();
                    formatter.Serialize(fs, obj);
                }
                Console.WriteLine($"对象已成功序列化到 {filePath}");
            }
            catch (Exception ex)
            {
                Console.WriteLine($"序列化失败: {ex.Message}");
            }
        }

        // 从二进制文件反序列化对象
        public static T LoadFromBinaryFile<T>(string filePath)
        {
            try
            {
                using (FileStream fs = new FileStream(filePath, FileMode.Open))
                {
                    BinaryFormatter formatter = new BinaryFormatter();
                    return (T)formatter.Deserialize(fs);
                }
            }
            catch (FileNotFoundException)
            {
                MessageBox.Show("错误：文件未找到");
                return default;
            }
            catch (Exception ex)
            {
                MessageBox.Show($"反序列化失败: {ex.Message}");
                return default;
            }
        }
    }
}
