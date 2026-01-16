using System;
using System.Collections.Generic;
using System.Linq;

namespace WpfBase
{
    public static class VsPathTool
    {
        public static List<VisualStudioInfo> GetInstalledVisualStudios()
        {
            var vsList = new List<VisualStudioInfo>();

            try
            {
                // 使用项目中的VSWhere.exe工具获取路径信息
                var vsWherePath = System.IO.Path.Combine(AppDomain.CurrentDomain.BaseDirectory, "vswhere.exe");
                var vsWhereInstances = new List<VisualStudioInfo>();

                if (System.IO.File.Exists(vsWherePath))
                {
                    // 执行vswhere.exe获取Visual Studio安装信息
                    var startInfo = new System.Diagnostics.ProcessStartInfo
                    {
                        FileName = vsWherePath,
                        Arguments = " -products * -format json -all",
                        UseShellExecute = false,
                        RedirectStandardOutput = true,
                        RedirectStandardError = true,
                        CreateNoWindow = true,
                        StandardOutputEncoding = System.Text.Encoding.UTF8
                    };

                    using (var process = System.Diagnostics.Process.Start(startInfo))
                    {
                        if (process != null)
                        {
                            var output = process.StandardOutput.ReadToEnd();
                            process.WaitForExit();

                            if (process.ExitCode == 0 && !string.IsNullOrWhiteSpace(output))
                            {
                                // 解析JSON输出
                                var vsInstances = Newtonsoft.Json.JsonConvert.DeserializeObject<List<VSWhereInstance>>(output);

                                foreach (var instance in vsInstances)
                                {
                                    if (!string.IsNullOrWhiteSpace(instance.installationPath))
                                    {
                                        var vsInfo = new VisualStudioInfo
                                        {
                                            DisplayName = instance.displayName ?? "Unknown Visual Studio",
                                            Version = instance.installationVersion ?? "Unknown Version",
                                            InstallationPath = instance.installationPath
                                        };

                                        // 通过获取到的路径检索MsBuild.exe的位置
                                        vsInfo.MsBuildPath = FindMsBuildPath(instance.installationPath);

                                        if (!string.IsNullOrWhiteSpace(vsInfo.MsBuildPath))
                                        {
                                            vsWhereInstances.Add(vsInfo);
                                        }
                                    }
                                }
                            }
                        }
                    }
                }

                vsList.AddRange(vsWhereInstances);

                // 去重并按版本排序
                var distinctVsList = vsList
                    .Where(vs => !string.IsNullOrWhiteSpace(vs.InstallationPath))
                    .GroupBy(vs => vs.InstallationPath)
                    .Select(g => g.First())
                    .OrderByDescending(vs => GetVersionNumber(vs.Version))
                    .ToList();

                return distinctVsList;
            }
            catch (Exception ex)
            {
                // 记录错误但不抛出异常，返回空列表
                System.Diagnostics.Debug.WriteLine($"获取Visual Studio信息时出错: {ex.Message}");
                return new List<VisualStudioInfo>();
            }
        }

        /// <summary>
        /// 在指定路径中查找MSBuild.exe
        /// </summary>
        /// <param name="vsInstallationPath">Visual Studio安装路径</param>
        /// <returns>MSBuild.exe路径，如果未找到则返回null</returns>
        public static string FindMsBuildPath(string vsInstallationPath)
        {
            if (string.IsNullOrWhiteSpace(vsInstallationPath))
                return null;

            var msBuildPaths = new[]
            {
                System.IO.Path.Combine(vsInstallationPath, "MSBuild", "Current", "Bin", "MSBuild.exe"),
                System.IO.Path.Combine(vsInstallationPath, "MSBuild", "15.0", "Bin", "MSBuild.exe"),
                System.IO.Path.Combine(vsInstallationPath, "MSBuild", "14.0", "Bin", "MSBuild.exe"),
                System.IO.Path.Combine(vsInstallationPath, "MSBuild", "12.0", "Bin", "MSBuild.exe")
            };

            foreach (var path in msBuildPaths)
            {
                if (System.IO.File.Exists(path))
                    return path;
            }

            // 如果在标准路径中未找到，尝试搜索子目录
            try
            {
                var msBuildFolder = System.IO.Path.Combine(vsInstallationPath, "MSBuild");
                if (System.IO.Directory.Exists(msBuildFolder))
                {
                    var msBuildFiles = System.IO.Directory.GetFiles(msBuildFolder, "MSBuild.exe", System.IO.SearchOption.AllDirectories);
                    if (msBuildFiles.Length > 0)
                        return msBuildFiles[0];
                }
            }
            catch
            {
                // 忽略搜索错误
            }

            return null;
        }

        /// <summary>
        /// 将版本字符串转换为可比较的数字
        /// </summary>
        /// <param name="version">版本字符串</param>
        /// <returns>版本数字</returns>
        public static decimal GetVersionNumber(string version)
        {
            if (string.IsNullOrWhiteSpace(version))
                return 0;

            try
            {
                // 提取主版本号和次版本号
                var parts = version.Split('.');
                if (parts.Length >= 2)
                {
                    var major = decimal.TryParse(parts[0], out var m) ? m : 0;
                    var minor = decimal.TryParse(parts[1], out var n) ? n : 0;
                    return major + minor / 100;
                }
                else if (decimal.TryParse(parts[0], out var singleVersion))
                {
                    return singleVersion;
                }
            }
            catch
            {
                // 忽略解析错误
            }

            return 0;
        }
    }
}
