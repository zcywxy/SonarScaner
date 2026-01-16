using System;
using System.Diagnostics;
using System.IO;
using System.Threading.Tasks;

namespace WpfBase
{
    /// <summary>
    /// Sonar扫描结果类
    /// </summary>
    public class ScanResult
    {
        public bool Success { get; set; }
        public string Message { get; set; }
        public string Output { get; set; }
        public string Error { get; set; }
    }

    /// <summary>
    /// Sonar扫描器工具类
    /// </summary>
    public static class SonarScanner
    {
        /// <summary>
        /// 获取SonarScanner.MSBuild.exe的路径
        /// </summary>
        /// <returns>SonarScanner.MSBuild.exe的完整路径，如果未找到则返回null</returns>
        public static string GetSonarScannerPath()
        {
            try
            {
                // 首先尝试从应用程序输出目录下的sonar文件夹中查找
                string appDir = Path.GetDirectoryName(System.Reflection.Assembly.GetExecutingAssembly().Location);
                string outputScannerPath = Path.Combine(appDir, "sonar", "SonarScanner.MSBuild.exe");
                
                if (File.Exists(outputScannerPath))
                {
                    return outputScannerPath;
                }
                
                // 其次尝试从应用程序目录下的sonar文件夹中查找
                string baseDir = AppDomain.CurrentDomain.BaseDirectory;
                string localScannerPath = Path.Combine(baseDir, "sonar", "SonarScanner.MSBuild.exe");
                
                if (File.Exists(localScannerPath))
                {
                    return localScannerPath;
                }
                
                // 如果本地没有找到，尝试从环境变量中查找
                string sonarScannerDir = Environment.GetEnvironmentVariable("SONAR_SCANNER_HOME");
                if (!string.IsNullOrEmpty(sonarScannerDir))
                {
                    string envScannerPath = Path.Combine(sonarScannerDir, "SonarScanner.MSBuild.exe");
                    if (File.Exists(envScannerPath))
                    {
                        return envScannerPath;
                    }
                }
                
                // 尝试从Program Files中查找
                string programFiles = Environment.GetFolderPath(Environment.SpecialFolder.ProgramFilesX86);
                string programScannerPath = Path.Combine(programFiles, "SonarScanner", "SonarScanner.MSBuild.exe");
                if (File.Exists(programScannerPath))
                {
                    return programScannerPath;
                }
                
                // 尝试从Program Files (x86)中查找
                string programFilesX86 = Environment.GetFolderPath(Environment.SpecialFolder.ProgramFiles);
                string programScannerX86Path = Path.Combine(programFilesX86, "SonarScanner", "SonarScanner.MSBuild.exe");
                if (File.Exists(programScannerX86Path))
                {
                    return programScannerX86Path;
                }
                
                return null;
            }
            catch (Exception)
            {
                return null;
            }
        }
        /// <summary>
        /// 执行Sonar扫描
        /// </summary>
        /// <param name="projectPath">项目路径</param>
        /// <param name="projectKey">项目键</param>
        /// <param name="hostUrl">Sonar服务器地址</param>
        /// <param name="token">Sonar令牌</param>
        /// <param name="msBuildPath">MSBuild路径</param>
        /// <param name="sonarScannerPath">SonarScanner.MSBuild.exe路径</param>
        /// <param name="outputHandler">输出处理程序</param>
        /// <returns>扫描结果</returns>
        public static async Task<ScanResult> ExecuteScanAsync(string projectPath, string projectKey, 
            string hostUrl, string token, string msBuildPath, string sonarScannerPath,
            Action<string> outputHandler = null)
        {
            try
            {
                // 1. 执行begin命令
                var beginResult = await ExecuteBeginCommandAsync(projectPath, projectKey, hostUrl, token, sonarScannerPath, outputHandler);
                if (!beginResult.Success)
                {
                    return new ScanResult
                    {
                        Success = false,
                        Message = "执行begin命令失败",
                        Output = beginResult.Output,
                        Error = beginResult.Error
                    };
                }

                // 2. 执行build命令
                var buildResult = await ExecuteBuildCommandAsync(projectPath, msBuildPath, outputHandler);
                if (!buildResult.Success)
                {
                    return new ScanResult
                    {
                        Success = false,
                        Message = "执行build命令失败",
                        Output = buildResult.Output,
                        Error = buildResult.Error
                    };
                }

                // 3. 执行end命令
                var endResult = await ExecuteEndCommandAsync(projectPath, token, sonarScannerPath, outputHandler);
                if (!endResult.Success)
                {
                    return new ScanResult
                    {
                        Success = false,
                        Message = "执行end命令失败",
                        Output = endResult.Output,
                        Error = endResult.Error
                    };
                }

                return new ScanResult
                {
                    Success = true,
                    Message = "扫描完成",
                    Output = "扫描流程已成功执行完成"
                };
            }
            catch (Exception ex)
            {
                return new ScanResult
                {
                    Success = false,
                    Message = $"扫描过程中发生异常: {ex.Message}",
                    Error = ex.ToString()
                };
            }
        }

        /// <summary>
        /// 执行begin命令
        /// </summary>
        private static async Task<ScanResult> ExecuteBeginCommandAsync(string projectPath, string projectKey, 
            string hostUrl, string token,string scannerPath, Action<string> outputHandler)
        {
            try
            {
                outputHandler?.Invoke("开始执行Sonar扫描初始化...");
                
                // 查找SonarScanner.MSBuild.exe路径
                if (string.IsNullOrEmpty(scannerPath))
                {
                    return new ScanResult
                    {
                        Success = false,
                        Message = "未找到SonarScanner.MSBuild.exe，请确保已安装SonarScanner for MSBuild"
                    };
                }

                // 构建命令参数
                string args = $@"begin /k:""{projectKey}"" /d:sonar.host.url=""{hostUrl}"" /d:sonar.token=""{token}""";

                // 执行命令
                var result = await ExecuteCommandAsync(scannerPath, args, projectPath, outputHandler);
                
                outputHandler?.Invoke("Sonar扫描初始化完成");
                return result;
            }
            catch (Exception ex)
            {
                return new ScanResult
                {
                    Success = false,
                    Message = $"执行begin命令时发生异常: {ex.Message}",
                    Error = ex.ToString()
                };
            }
        }

        /// <summary>
        /// 执行build命令
        /// </summary>
        private static async Task<ScanResult> ExecuteBuildCommandAsync(string projectPath, string msBuildPath, 
            Action<string> outputHandler)
        {
            try
            {
                outputHandler?.Invoke("开始构建项目...");
                
                if (string.IsNullOrEmpty(msBuildPath) || !File.Exists(msBuildPath))
                {
                    return new ScanResult
                    {
                        Success = false,
                        Message = "MSBuild路径无效或文件不存在"
                    };
                }

                // 构建命令参数
                string args = "/t:Rebuild";

                // 执行命令
                var result = await ExecuteCommandAsync(msBuildPath, args, projectPath, outputHandler);
                
                outputHandler?.Invoke("项目构建完成");
                return result;
            }
            catch (Exception ex)
            {
                return new ScanResult
                {
                    Success = false,
                    Message = $"执行build命令时发生异常: {ex.Message}",
                    Error = ex.ToString()
                };
            }
        }

        /// <summary>
        /// 执行end命令
        /// </summary>
        private static async Task<ScanResult> ExecuteEndCommandAsync(string projectPath, string token, string scannerPath,
            Action<string> outputHandler)
        {
            try
            {
                outputHandler?.Invoke("开始完成Sonar扫描...");
                
                if (string.IsNullOrEmpty(scannerPath))
                {
                    return new ScanResult
                    {
                        Success = false,
                        Message = "未找到SonarScanner.MSBuild.exe，请确保已安装SonarScanner for MSBuild"
                    };
                }

                // 构建命令参数
                string args = $@"end /d:sonar.token=""{token}""";

                // 执行命令
                var result = await ExecuteCommandAsync(scannerPath, args, projectPath, outputHandler);
                
                outputHandler?.Invoke("Sonar扫描完成");
                return result;
            }
            catch (Exception ex)
            {
                return new ScanResult
                {
                    Success = false,
                    Message = $"执行end命令时发生异常: {ex.Message}",
                    Error = ex.ToString()
                };
            }
        }

        /// <summary>
        /// 执行命令
        /// </summary>
        private static async Task<ScanResult> ExecuteCommandAsync(string fileName, string arguments, 
            string workingDirectory, Action<string> outputHandler)
        {
            try
            {
                var startInfo = new ProcessStartInfo
                {
                    FileName = fileName,
                    Arguments = arguments,
                    WorkingDirectory = workingDirectory,
                    UseShellExecute = false,
                    RedirectStandardOutput = true,
                    RedirectStandardError = true,
                    CreateNoWindow = true
                };

                using (var process = Process.Start(startInfo))
                {
                    if (process == null)
                    {
                        return new ScanResult
                        {
                            Success = false,
                            Message = "无法启动进程"
                        };
                    }

                    string output = await process.StandardOutput.ReadToEndAsync();
                    string error = await process.StandardError.ReadToEndAsync();
                    
                    // 输出日志
                    /*if (!string.IsNullOrWhiteSpace(output))
                    {
                        outputHandler?.Invoke(output);
                    }*/
                    
                    if (!string.IsNullOrWhiteSpace(error))
                    {
                        outputHandler?.Invoke($"错误: {error}");
                    }

                    await Task.Run(() => process.WaitForExit());

                    return new ScanResult
                    {
                        Success = process.ExitCode == 0,
                        Message = process.ExitCode == 0 ? "命令执行成功" : $"命令执行失败，退出代码: {process.ExitCode}",
                        Output = output,
                        Error = error
                    };
                }
            }
            catch (Exception ex)
            {
                return new ScanResult
                {
                    Success = false,
                    Message = $"执行命令时发生异常: {ex.Message}",
                    Error = ex.ToString()
                };
            }
        }
    }
}