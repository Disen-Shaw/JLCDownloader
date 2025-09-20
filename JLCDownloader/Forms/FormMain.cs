using JLC3dDownloader.Utils;
using System;
using System.Collections.Generic;
using System.ComponentModel;
using System.Data;
using System.Drawing;
using System.IO;
using System.Linq;
using System.Text;
using System.Threading;
using System.Threading.Tasks;
using System.Windows.Forms;

namespace JLC3dDownloader
{
    /// <summary>
    /// 主界面
    /// </summary>
    public partial class FormMain : Form
    {
        #region 私有成员

        /// <summary>
        /// 软件存储信息, 可保存多个存储路径, 在 Combobox 中选择
        /// </summary>
        private class StorageMessage
        {
            /// <summary>
            /// 保存文件路径
            /// </summary>
            public List<string> SavePath;

            /// <summary>
            /// 上次选择的索引
            /// </summary>
            public int LastSelectedIndex;
        }
        private StorageMessage _storageMessage;
        private string _storageFilePath = $@"{Directory.GetCurrentDirectory()}\Settings\StorageMessage.json";
        /// <summary>
        /// 最多存储的路径数量
        /// </summary>
        private const int MAX_STORAGE_PATH_COUNT = 8;

        #endregion @私有成员

        #region 公有方法
        /// <summary>
        /// 构造方法
        /// </summary>
        public FormMain()
        {
            InitializeComponent();

            MaximizeBox = false;
            FormBorderStyle = FormBorderStyle.FixedSingle;

            KeyPreview = true;
        }

        /// <summary>
        /// 快捷键
        /// </summary>
        /// <param name="msg"></param>
        /// <param name="keyData"></param>
        /// <returns></returns>
        protected override bool ProcessCmdKey(ref Message msg, Keys keyData)
        {
            if(keyData == (Keys.Control | Keys.W))
            {
                Application.Exit();
            }

            // CTRL + R 添加存储路径
            if (keyData == (Keys.Control | Keys.R))
            {
                AddStoragePath();
                return true;
            }

            // CTRL + K 跳转到文件名输入框
            if (keyData == (Keys.Control | Keys.J))
            {
                txtBxDeviceCode.Focus();
                return true;
            }

            // CTRL + J 跳转到元器件编码输入框
            if (keyData == (Keys.Control | Keys.K))
            {
                txtBxFileName.Focus();
                return true;
            }

            // CTRL + Enter 开始下载
            if (keyData == (Keys.Control | Keys.Enter))
            {
                // 下载
                StartDownload();
                return true;
            }

            return base.ProcessCmdKey(ref msg, keyData);
        }

        #endregion @公有方法

        #region 私有方法

        /// <summary>
        /// 下载立创相关封装信息
        /// </summary>
        /// <returns></returns>
        private void StartDownload()
        {
            // 目标文件名
            LogAppend($"开始下载 {txtBxFileName.Text} ...");
            JLCRequest.Request(txtBxDeviceCode.Text, cmbxSavePath.Text, txtBxFileName.Text);
        }

        /// <summary>
        /// 添加存储路径
        /// </summary>
        private void AddStoragePath()
        {
            using (FolderBrowserDialog dialog = new FolderBrowserDialog())
            {
                dialog.Description = "选择保存路径";
                dialog.ShowNewFolderButton = true;
                if (dialog.ShowDialog() == DialogResult.OK)
                {
                    string path = dialog.SelectedPath;
                    if (_storageMessage.SavePath.Contains(path))
                    {
                        cmbxSavePath.SelectedItem = path;
                    }
                    else
                    {
                        if (_storageMessage.SavePath.Count >= MAX_STORAGE_PATH_COUNT)
                        {
                            _storageMessage.SavePath.RemoveAt(0);
                            cmbxSavePath.Items.RemoveAt(0);
                        }
                        _storageMessage.SavePath.Add(path);
                        cmbxSavePath.Items.Add(path);
                        cmbxSavePath.SelectedItem = path;
                        JsonHelper.WriteJsonFile(_storageFilePath, _storageMessage);
                    }
                }
            }
        }

        /// <summary>
        /// 添加 LOG 信息
        /// </summary>
        /// <param name="message"></param>
        private void LogAppend(string message)
        {
            if(txtBxLog.InvokeRequired)
            {
                txtBxLog.Invoke(new Action<string>(LogAppend), message);
            }
            else
            {
                string logInfo = $"[ {DateTime.Now.ToString()} ]\t\t\t\t\t{message}";
                string[] lines = txtBxLog.Lines;
                if(lines.Length > 500)
                {
                    lines = lines.Skip(lines.Length - 50).ToArray();
                }
                txtBxLog.Lines = lines.Append(logInfo).ToArray();
            }
        }

        #endregion @私有方法

        #region 界面控件回调

        #region 基本界面功能
        /// <summary>
        /// 界面加载回调
        /// </summary>
        /// <param name="sender"></param>
        /// <param name="e"></param>
        private void FormMain_Load(object sender, EventArgs e)
        {
            Text += " v" + Application.ProductVersion;

            // 检测存储路径
            if(!Directory.Exists(_storageFilePath))
            {
                Directory.CreateDirectory(Path.GetDirectoryName(_storageFilePath));
            }
            _storageMessage = JsonHelper.ReadJsonFile<StorageMessage>(_storageFilePath);
            if(_storageMessage == null)
            {
                _storageMessage = new StorageMessage()
                {
                    SavePath = new List<string>()
                };
                JsonHelper.WriteJsonFile(_storageFilePath, _storageMessage);
            }

            // 初始化存储路径选项
            for(int i = 0; i < _storageMessage.SavePath.Count; i++)
            {
                var v = _storageMessage.SavePath[i];
                if (Directory.Exists(v))
                {
                    cmbxSavePath.Items.Add(v);
                }
                else
                {
                    _storageMessage.SavePath.RemoveAt(i);
                    JsonHelper.WriteJsonFile(_storageFilePath, _storageMessage);
                }
            }
            
            if (cmbxSavePath.Items.Count > 0)
            {
                if(_storageMessage.LastSelectedIndex >= 0 && _storageMessage.LastSelectedIndex < cmbxSavePath.Items.Count)
                {
                    cmbxSavePath.SelectedIndex = _storageMessage.LastSelectedIndex;
                }
                else
                {
                    cmbxSavePath.SelectedIndex = cmbxSavePath.Items.Count - 1;
                }
            }

            JLCRequest.MessageCallback = LogAppend;
        }

        /// <summary>
        /// 设置保存路径
        /// </summary>
        /// <param name="sender"></param>
        /// <param name="e"></param>
        private void tsBtnSearchSavePath_Click(object sender, EventArgs e)
        {
            AddStoragePath();
        }

        /// <summary>
        /// 选择保存路径索引改变
        /// </summary>
        /// <param name="sender"></param>
        /// <param name="e"></param>
        private void cmbxSavePath_SelectedIndexChanged(object sender, EventArgs e)
        {
            _storageMessage.LastSelectedIndex = cmbxSavePath.SelectedIndex;
            JsonHelper.WriteJsonFile(_storageFilePath, _storageMessage);
        }

        /// <summary>
        /// 切换到顶层窗口
        /// </summary>
        /// <param name="sender"></param>
        /// <param name="e"></param>
        private void tsBtnTopMost_Click(object sender, EventArgs e)
        {
            if (TopMost)
            {
                TopMost = false;
                tsBtnTopMost.Text = "↑";
                LogAppend("已切换到普通显示");
                tsBtnTopMost.BackColor = Color.CornflowerBlue;
            }
            else
            {
                TopMost = true;
                tsBtnTopMost.Text = "↓";
                LogAppend("已切换到顶层显示");
                tsBtnTopMost.BackColor = SystemColors.Control;
            }
        }

        #endregion @基本界面功能

        #region 应用功能

        /// <summary>
        /// 普通下载元器件控件回调
        /// </summary>
        /// <param name="sender"></param>
        /// <param name="e"></param>
        private void btnNormalDownload_Click(object sender, EventArgs e)
        {
            StartDownload();
        }

        /// <summary>
        /// 选择 CSV 批量下载
        /// </summary>
        /// <param name="sender"></param>
        /// <param name="e"></param>
        private void btnSearchCsvFile_Click(object sender, EventArgs e)
        {
            using (OpenFileDialog ofd = new OpenFileDialog())
            {
                ofd.Title = "选择 CSV 文件";
                ofd.Filter = "CSV 文件 (*.csv)|*.csv|所有文件 (*.*)|*.*";
                ofd.Multiselect = false;
                if (ofd.ShowDialog() == DialogResult.OK)
                {
                    txtBxCsvFilePath.Text = ofd.FileName;
                }
            }
        }

        /// <summary>
        /// 开始批量下载
        /// CSV 批量下载格式: 元器件名称/封装名 | 元器件编码
        /// </summary>
        /// <param name="sender"></param>
        /// <param name="e"></param>
        private void btnMultipDownload_Click(object sender, EventArgs e)
        {
            if(File.Exists(txtBxCsvFilePath.Text))
            {
                var lines = File.ReadAllLines(txtBxCsvFilePath.Text);
                var data = from line in lines
                           let values = line.Split(',')
                           select new
                           {
                               device = values[0],
                               code = values[1]
                           };
                LogAppend("识别到 " + data.Count() + " 条元器件信息, 开始下载...");
                Dictionary<string, string> objectDic = new Dictionary<string, string>();
                foreach (var item in data)
                {
                    objectDic.Add(item.device, item.code);
                    JLCRequest.Request(item.code, cmbxSavePath.Text, item.device);
                    // 防止被锁 IP
                    Thread.Sleep(200);
                }
            }
            else
            {
                LogAppend("尚未选择 CSV 文件");
            }
        }

        #endregion @应用功能

        #endregion @界面控件回调
    }
}


