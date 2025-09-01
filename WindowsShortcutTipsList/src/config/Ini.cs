using System;
using System.Collections.Generic;
using System.IO;
using System.Text;
using System.Windows.Forms;

using static WindowsShortcutTipsList.src.utilitys.WinAPI;

namespace WindowsShortcutTipsList.src.config
{

    public class Ini
    {
        /// <summary>
        ///  設定ファイル名
        /// </summary>
        private const string APPINITCONFIG = "WindowsShortcutTipsList.ini";

        /// <summary>
        /// INI読み込みサイズ
        /// </summary>
        private const int BUFFSIZE = 500;

        public struct DataStruct
        {
            public string FileName { get; set; }

            public string Name { get; set; }
        }

        /// <summary>
        /// チェック元のデータ
        /// </summary>
        private readonly List<DataStruct> _DataList = new List<DataStruct>();

        /// <summary>
        /// チェック元のデータ
        /// </summary>
        public List<DataStruct> DataList
        {
            get => _DataList;
        }

        /// <summary>
        /// 設定ファイル
        /// </summary>
        public Ini()
        {
            Read();
        }

        /// <summary>
        /// 設定ファイル読み込み
        /// </summary>
        private void Read()
        {
            int capacitySize = BUFFSIZE;
            StringBuilder sb = new StringBuilder(capacitySize);
            string appPath = Application.StartupPath;
            string iniPath = Path.Combine(appPath, APPINITCONFIG);

            GetPrivateProfileString("tips", "tipsnum", string.Empty, sb, Convert.ToUInt32(sb.Capacity), iniPath);
            int num = int.Parse(sb.ToString());

            string str;
            string[] arry;
            for (int ii = 0; ii < num; ii++)
            {
                string kyeString = "tips" + (ii + 1).ToString("D2");
                GetPrivateProfileString("tips", kyeString, string.Empty, sb, Convert.ToUInt32(sb.Capacity), iniPath);
                str = sb.ToString();
                try
                {
                    arry = str.Split(',');
                    DataStruct data = new DataStruct
                    {
                        FileName = arry[0],
                        Name = arry[1]
                    };
                    DataList.Add(data);
                }
                catch
                {
                }

            }

        }
    }
}
