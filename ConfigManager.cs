using System;
using System.Collections.Generic;
using System.IO;
using Newtonsoft.Json;

namespace WpfBase
{
    /// <summary>
    /// Sonar扫描配置类
    /// </summary>
    public class SonarConfig
    {
        /// <summary>
        /// Sonar服务器地址
        /// </summary>
        public string SonarHostUrl { get; set; } = "";

        /// <summary>
        /// Sonar项目令牌列表
        /// </summary>
        public List<string> SonarProjectTokenList { get; set; } = new List<string>();

        /// <summary>
        /// Sonar用户令牌
        /// </summary>
        public string SonarUserToken { get; set; } = "";

        /// <summary>
        /// Sonar项目路径
        /// </summary>
        public List<string> SonarProjectPath { get; set; } = new List<string>();
    }

    /// <summary>
    /// 配置文件工具类
    /// </summary>
    public static class ConfigManager
    {
        private static readonly string ConfigFilePath = Path.Combine(AppDomain.CurrentDomain.BaseDirectory, "config.json");

        /// <summary>
        /// 读取配置文件
        /// </summary>
        /// <returns>SonarConfig对象</returns>
        public static SonarConfig LoadConfig()
        {
            try
            {
                if (File.Exists(ConfigFilePath))
                {
                    string json = File.ReadAllText(ConfigFilePath);
                    var config = JsonConvert.DeserializeObject<SonarConfig>(json);
                    return config ?? new SonarConfig();
                }
            }
            catch (Exception ex)
            {
                System.Diagnostics.Debug.WriteLine($"读取配置文件时出错: {ex.Message}");
            }

            // 如果文件不存在或读取失败，返回默认配置
            return new SonarConfig();
        }

        /// <summary>
        /// 保存配置到文件
        /// </summary>
        /// <param name="config">要保存的配置对象</param>
        /// <returns>保存是否成功</returns>
        public static bool SaveConfig(SonarConfig config)
        {
            try
            {
                if (config == null)
                    return false;

                string json = JsonConvert.SerializeObject(config, Formatting.Indented);
                File.WriteAllText(ConfigFilePath, json);
                return true;
            }
            catch (Exception ex)
            {
                System.Diagnostics.Debug.WriteLine($"保存配置文件时出错: {ex.Message}");
                return false;
            }
        }

        /// <summary>
        /// 获取配置文件路径
        /// </summary>
        /// <returns>配置文件的完整路径</returns>
        public static string GetConfigFilePath()
        {
            return ConfigFilePath;
        }
    }
}