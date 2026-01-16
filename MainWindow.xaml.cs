using System;
using System.Collections.Generic;
using System.IO;
using System.Linq;
using System.Threading.Tasks;
using System.Windows;

namespace WpfBase
{
    /// <summary>
    /// MainWindow.xaml 的交互逻辑
    /// </summary>
    public partial class MainWindow : Window
    {
        private SonarConfig _config;

        public MainWindow()
        {
            InitializeComponent();
            LoadInstalledVisualStudios();
            LoadSonarConfig();
        }

        private void LoadInstalledVisualStudios()
        {
            try
            {
                var vsVersions = VsPathTool.GetInstalledVisualStudios();
                
                if (vsVersions.Any())
                {
                    VsComboBox.ItemsSource = vsVersions;
                    VsComboBox.SelectedIndex = 0;
                }
                else
                {
                    VsComboBox.ItemsSource = new List<VisualStudioInfo> { 
                        new VisualStudioInfo { DisplayName = "未检测到Visual Studio安装" }
                    };
                    VsComboBox.SelectedIndex = 0;
                }
            }
            catch (Exception ex)
            {
                MessageBox.Show($"检测Visual Studio时出错: {ex.Message}", "错误", MessageBoxButton.OK, MessageBoxImage.Error);
            }
        }

        private void LoadSonarConfig()
        {
            try
            {
                _config = ConfigManager.LoadConfig();
                
                // 加载配置到界面
                SonarHostUrlTextBox.Text = _config.SonarHostUrl;
                SonarUserTokenTextBox.Text = _config.SonarUserToken;
                
                // 加载项目令牌列表到下拉框
                UpdateProjectTokenComboBox();
                
                // 加载项目路径列表到下拉框
                UpdateProjectPathComboBox();
            }
            catch (Exception ex)
            {
                MessageBox.Show($"加载Sonar配置时出错: {ex.Message}", "错误", MessageBoxButton.OK, MessageBoxImage.Error);
            }
        }

        private void UpdateProjectTokenComboBox()
        {
            var items = new List<string>(_config.SonarProjectTokenList);
            
            // 如果当前下拉框中有文本但不在列表中，也添加进去
            if (!string.IsNullOrWhiteSpace(SonarProjectTokenComboBox.Text) && 
                !items.Contains(SonarProjectTokenComboBox.Text))
            {
                items.Insert(0, SonarProjectTokenComboBox.Text);
            }
            
            SonarProjectTokenComboBox.ItemsSource = items;
            
            // 如果有项目令牌，默认选择第一个
            if (items.Any())
            {
                SonarProjectTokenComboBox.SelectedIndex = 0;
            }
        }

        private void UpdateProjectPathComboBox()
        {
            var items = new List<string>(_config.SonarProjectPath);
            
            // 如果当前下拉框中有文本但不在列表中，也添加进去
            if (!string.IsNullOrWhiteSpace(SonarProjectPathComboBox.Text) && 
                !items.Contains(SonarProjectPathComboBox.Text))
            {
                items.Insert(0, SonarProjectPathComboBox.Text);
            }
            
            SonarProjectPathComboBox.ItemsSource = items;
            
            // 如果有项目路径，默认选择第一个
            if (items.Any())
            {
                SonarProjectPathComboBox.SelectedIndex = 0;
            }
        }

        private void SaveSonarConfig()
        {
            try
            {
                // 从界面获取配置
                _config.SonarHostUrl = SonarHostUrlTextBox.Text;
                _config.SonarUserToken = SonarUserTokenTextBox.Text;
                
                // 保存配置
                ConfigManager.SaveConfig(_config);
            }
            catch (Exception ex)
            {
                MessageBox.Show($"保存Sonar配置时出错: {ex.Message}", "错误", MessageBoxButton.OK, MessageBoxImage.Error);
            }
        }

        /// <summary>
        /// Visual Studio版本选择变化事件处理
        /// </summary>
        /// <param name="sender">事件发送者</param>
        /// <param name="e">事件参数</param>
        private void VsComboBox_SelectionChanged(object sender, System.Windows.Controls.SelectionChangedEventArgs e)
        {
            // 可以在这里添加选择变化后的处理逻辑
            // 例如：更新界面、加载相关配置等
        }

        /// <summary>
        /// Sonar服务器地址文本变化事件处理
        /// </summary>
        private void SonarHostUrlTextBox_TextChanged(object sender, System.Windows.Controls.TextChangedEventArgs e)
        {
            _config.SonarHostUrl = SonarHostUrlTextBox.Text;
        }

        /// <summary>
        /// Sonar用户令牌文本变化事件处理
        /// </summary>
        private void SonarUserTokenTextBox_TextChanged(object sender, System.Windows.Controls.TextChangedEventArgs e)
        {
            _config.SonarUserToken = SonarUserTokenTextBox.Text;
        }

        /// <summary>
        /// Sonar项目令牌选择变化事件处理
        /// </summary>
        private void SonarProjectTokenComboBox_SelectionChanged(object sender, System.Windows.Controls.SelectionChangedEventArgs e)
        {
            // 选择变化时不需要特殊处理，因为我们在添加时已经更新了配置
        }

        /// <summary>
        /// 添加项目令牌按钮点击事件处理
        /// </summary>
        private void AddProjectTokenButton_Click(object sender, RoutedEventArgs e)
        {
            string newToken = SonarProjectTokenComboBox.Text;
            
            if (!string.IsNullOrWhiteSpace(newToken))
            {
                // 如果令牌已存在，不重复添加
                if (!_config.SonarProjectTokenList.Contains(newToken))
                {
                    _config.SonarProjectTokenList.Add(newToken);
                    UpdateProjectTokenComboBox();
                    SaveSonarConfig();
                }
            }
            else
            {
                MessageBox.Show("请输入有效的项目令牌", "提示", MessageBoxButton.OK, MessageBoxImage.Information);
            }
        }

        /// <summary>
        /// Sonar项目路径选择变化事件处理
        /// </summary>
        private void SonarProjectPathComboBox_SelectionChanged(object sender, System.Windows.Controls.SelectionChangedEventArgs e)
        {
            // 选择变化时不需要特殊处理，因为我们在添加时已经更新了配置
        }

        /// <summary>
        /// 添加项目路径按钮点击事件处理
        /// </summary>
        private void AddProjectPathButton_Click(object sender, RoutedEventArgs e)
        {
            string newPath = SonarProjectPathComboBox.Text;
            
            if (!string.IsNullOrWhiteSpace(newPath))
            {
                // 如果路径已存在，不重复添加
                if (!_config.SonarProjectPath.Contains(newPath))
                {
                    _config.SonarProjectPath.Add(newPath);
                    UpdateProjectPathComboBox();
                    SaveSonarConfig();
                }
            }
            else
            {
                MessageBox.Show("请输入有效的项目路径", "提示", MessageBoxButton.OK, MessageBoxImage.Information);
            }
        }

        /// <summary>
        /// 保存配置按钮点击事件处理
        /// </summary>
        private void SaveConfigButton_Click(object sender, RoutedEventArgs e)
        {
            try
            {
                // 从界面获取最新配置
                _config.SonarHostUrl = SonarHostUrlTextBox.Text;
                _config.SonarUserToken = SonarUserTokenTextBox.Text;
                
                // 处理项目令牌下拉框
                string currentToken = SonarProjectTokenComboBox.Text;
                if (!string.IsNullOrWhiteSpace(currentToken))
                {
                    // 如果当前文本不在列表中，添加到列表
                    if (!_config.SonarProjectTokenList.Contains(currentToken))
                    {
                        _config.SonarProjectTokenList.Add(currentToken);
                    }
                    // 将当前选中的令牌移到列表第一位（作为默认值）
                    _config.SonarProjectTokenList.Remove(currentToken);
                    _config.SonarProjectTokenList.Insert(0, currentToken);
                }
                
                // 处理项目路径下拉框
                string currentPath = SonarProjectPathComboBox.Text;
                if (!string.IsNullOrWhiteSpace(currentPath))
                {
                    // 如果当前文本不在列表中，添加到列表
                    if (!_config.SonarProjectPath.Contains(currentPath))
                    {
                        _config.SonarProjectPath.Add(currentPath);
                    }
                    // 将当前选中的路径移到列表第一位（作为默认值）
                    _config.SonarProjectPath.Remove(currentPath);
                    _config.SonarProjectPath.Insert(0, currentPath);
                }
                
                // 保存配置
                bool success = ConfigManager.SaveConfig(_config);
                
                if (success)
                {
                    MessageBox.Show("配置保存成功！", "成功", MessageBoxButton.OK, MessageBoxImage.Information);
                    // 保存成功后更新下拉框显示
                    UpdateProjectTokenComboBox();
                    UpdateProjectPathComboBox();
                }
                else
                {
                    MessageBox.Show("配置保存失败，请检查文件权限。", "错误", MessageBoxButton.OK, MessageBoxImage.Error);
                }
            }
            catch (Exception ex)
            {
                MessageBox.Show($"保存配置时出错: {ex.Message}", "错误", MessageBoxButton.OK, MessageBoxImage.Error);
            }
        }

        /// <summary>
        /// 添加日志到日志文本框
        /// </summary>
        /// <param name="message">日志消息</param>
        private void AppendLog(string message)
        {
            if (string.IsNullOrWhiteSpace(message))
                return;
                
            string timestamp = DateTime.Now.ToString("yyyy-MM-dd HH:mm:ss");
            LogTextBox.AppendText($"[{timestamp}] {message}{Environment.NewLine}");
            LogTextBox.ScrollToEnd();
        }

        /// <summary>
        /// 开始扫描按钮点击事件处理
        /// </summary>
        private void StartScanButton_Click(object sender, RoutedEventArgs e)
        {
            // 保存当前配置
            SaveSonarConfig();
            
            // 验证必要配置
            if (string.IsNullOrWhiteSpace(_config.SonarHostUrl))
            {
                MessageBox.Show("请输入Sonar服务器地址", "配置错误", MessageBoxButton.OK, MessageBoxImage.Warning);
                return;
            }
            
            if (string.IsNullOrWhiteSpace(_config.SonarUserToken))
            {
                MessageBox.Show("请输入Sonar用户令牌", "配置错误", MessageBoxButton.OK, MessageBoxImage.Warning);
                return;
            }
            
            // 获取选中的Visual Studio
            var selectedVS = VsComboBox.SelectedItem as VisualStudioInfo;
            if (selectedVS == null || string.IsNullOrWhiteSpace(selectedVS.MsBuildPath))
            {
                MessageBox.Show("请选择有效的Visual Studio版本", "配置错误", MessageBoxButton.OK, MessageBoxImage.Warning);
                return;
            }
            
            // 获取选中的项目令牌
            string selectedProjectToken = SonarProjectTokenComboBox.Text;
            if (string.IsNullOrWhiteSpace(selectedProjectToken))
            {
                MessageBox.Show("请选择或输入Sonar项目令牌", "配置错误", MessageBoxButton.OK, MessageBoxImage.Warning);
                return;
            }
            
            // 获取选中的项目路径
            string selectedProjectPath = SonarProjectPathComboBox.Text;
            if (string.IsNullOrWhiteSpace(selectedProjectPath))
            {
                MessageBox.Show("请选择或输入Sonar项目路径", "配置错误", MessageBoxButton.OK, MessageBoxImage.Warning);
                return;
            }
            
            // 验证项目路径是否存在
            if (!Directory.Exists(selectedProjectPath))
            {
                MessageBox.Show("项目路径不存在，请检查路径是否正确", "路径错误", MessageBoxButton.OK, MessageBoxImage.Warning);
                return;
            }
            
            // 清空日志
            LogTextBox.Clear();
            AppendLog($"准备开始扫描项目...");
            AppendLog($"服务器: {_config.SonarHostUrl}");
            AppendLog($"项目令牌: {selectedProjectToken}");
            AppendLog($"项目路径: {selectedProjectPath}");
            AppendLog($"Visual Studio: {selectedVS.DisplayName}");
            AppendLog($"MSBuild路径: {selectedVS.MsBuildPath}");
            
            // 获取SonarScanner.MSBuild.exe路径
            string sonarScannerPath = SonarScanner.GetSonarScannerPath();
            if (string.IsNullOrWhiteSpace(sonarScannerPath))
            {
                MessageBox.Show("未找到SonarScanner.MSBuild.exe，请确保已安装SonarScanner for MSBuild或将其放置在应用程序目录下的sonar文件夹中", 
                    "配置错误", MessageBoxButton.OK, MessageBoxImage.Warning);
                return;
            }
            
            AppendLog($"SonarScanner路径: {sonarScannerPath}");
            AppendLog(new string('=', 50));
            
            // 禁用扫描按钮，防止重复点击
            StartScanButton.IsEnabled = false;
            SaveConfigButton.IsEnabled = false;
            
            // 切换到扫描日志Tab页
            MainTabControl.SelectedIndex = 1;
            
            // 异步执行扫描
            _ = Task.Run(async () =>
            {
                try
                {
                    // 执行扫描
                    var result = await SonarScanner.ExecuteScanAsync(
                        selectedProjectPath,
                        selectedProjectToken,
                        _config.SonarHostUrl,
                        _config.SonarUserToken,
                        selectedVS.MsBuildPath,
                        sonarScannerPath,
                        (message) => Dispatcher.Invoke(() => AppendLog(message))
                    );
                    
                    // 显示扫描结果
                    Dispatcher.Invoke(() =>
                    {
                        AppendLog(new string('=', 50));
                        if (result.Success)
                        {
                            AppendLog($"扫描完成: {result.Message}");
                            MessageBox.Show("扫描成功完成！", "扫描结果", MessageBoxButton.OK, MessageBoxImage.Information);
                        }
                        else
                        {
                            AppendLog($"扫描失败: {result.Message}");
                            AppendLog($"错误信息: {result.Error}");
                            MessageBox.Show($"扫描失败: {result.Message}", "扫描结果", MessageBoxButton.OK, MessageBoxImage.Error);
                        }
                    });
                }
                catch (Exception ex)
                {
                    Dispatcher.Invoke(() =>
                    {
                        AppendLog($"扫描过程中发生异常: {ex.Message}");
                        MessageBox.Show($"扫描过程中发生异常: {ex.Message}", "错误", MessageBoxButton.OK, MessageBoxImage.Error);
                    });
                }
                finally
                {
                    // 重新启用按钮
                    Dispatcher.Invoke(() =>
                    {
                        StartScanButton.IsEnabled = true;
                        SaveConfigButton.IsEnabled = true;
                    });
                }
            });



        }
    }
}