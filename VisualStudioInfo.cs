
namespace WpfBase
{
    /// <summary>
    /// Visual Studio信息类
    /// </summary>
    public class VisualStudioInfo
    {
        public string DisplayName { get; set; }
        public string Version { get; set; }
        public string MsBuildPath { get; set; }
        public string InstallationPath { get; set; }

        public override string ToString()
        {
            return $"{DisplayName} (MsBuild: {System.IO.Path.GetFileName(MsBuildPath) ?? "未找到"})";
        }
    }
}
