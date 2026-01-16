# SonarQube扫描器使用说明

## 概述

本应用程序是一个图形化界面工具，用于执行SonarQube代码质量扫描。它集成了SonarScanner for MSBuild，可以通过简单的界面操作对.NET项目进行代码质量分析。

## 功能特点

- 图形化界面操作，简化命令行操作
- 支持多个项目配置保存和切换
- 实时显示扫描进度和日志
- 自动检测Visual Studio安装路径
- 支持自定义SonarQube服务器地址和令牌

## 使用步骤

### 1. 配置SonarQube服务器信息

1. 在"Sonar服务器地址"文本框中输入您的SonarQube服务器地址（例如：http://localhost:9000）
2. 在"Sonar用户令牌"文本框中输入您的SonarQube用户令牌

### 2. 配置项目信息

1. 在"Sonar项目令牌"下拉框中选择或输入项目令牌（项目令牌可在SonarQube服务器上生成）
2. 在"Sonar项目路径"下拉框中选择或输入要扫描的项目路径

### 3. 选择Visual Studio版本

1. 从"选择Visual Studio版本"下拉框中选择已安装的Visual Studio版本
2. 应用程序会自动检测并显示可用的Visual Studio安装

### 4. 执行扫描

1. 点击"保存配置"按钮保存当前配置
2. 点击"开始扫描"按钮开始执行扫描
3. 扫描进度和日志将显示在下方的日志区域
4. 扫描完成后会显示结果消息

## SonarQube整合方案

### 方案一：使用项目内置的SonarScanner

应用程序已内置了SonarScanner.MSBuild.exe及其依赖文件，位于项目目录的`sonar`文件夹中。这是最简单的使用方式，无需额外安装。

### 方案二：使用系统安装的SonarScanner

如果您已经在系统中安装了SonarScanner for MSBuild，应用程序会自动检测并使用系统安装的版本。

### 方案三：使用环境变量

设置环境变量`SONAR_SCANNER_HOME`指向SonarScanner安装目录，应用程序会自动使用该路径。

## 项目配置建议

### 1. SonarQube项目设置

1. 在SonarQube服务器上创建新项目
2. 生成项目令牌（Project Token）
3. 记录项目键（Project Key），通常使用项目名称作为标识

### 2. 项目要求

1. 确保项目是有效的.NET项目（包含.csproj或.sln文件）
2. 项目应能够成功构建
3. 建议在扫描前恢复NuGet包

### 3. 扫描参数说明

应用程序使用以下默认参数执行扫描：

```bash
# 1. 初始化扫描
SonarScanner.MSBuild.exe begin /k:"项目键" /d:sonar.host.url="服务器地址" /d:sonar.token="令牌"

# 2. 构建项目
MSBuild.exe /t:Rebuild

# 3. 完成扫描
SonarScanner.MSBuild.exe end /d:sonar.token="令牌"
```

## 常见问题解决

### 1. 找不到SonarScanner.MSBuild.exe

**解决方案**：
- 确保sonar文件夹中有SonarScanner.MSBuild.exe文件
- 或安装SonarScanner for MSBuild并添加到系统PATH
- 或设置SONAR_SCANNER_HOME环境变量

### 2. 扫描失败：构建错误

**解决方案**：
- 检查项目是否能够正常构建
- 确保选择了正确的Visual Studio版本
- 检查项目路径是否正确

### 3. 无法连接到SonarQube服务器

**解决方案**：
- 检查服务器地址是否正确
- 确保网络连接正常
- 检查防火墙设置
- 验证令牌是否有效

### 4. 项目令牌无效

**解决方案**：
- 在SonarQube服务器上重新生成项目令牌
- 确保令牌没有过期
- 检查令牌权限是否足够

## 高级配置

### 自定义SonarQube.Analysis.xml

您可以在项目目录中创建自定义的SonarQube.Analysis.xml文件，指定额外的扫描参数：

```xml
<?xml version="1.0" encoding="utf-8" ?>
<SonarQubeAnalysisProperties xmlns:xsi="http://www.w3.org/2001/XMLSchema-instance" xmlns:xsd="http://www.w3.org/2001/XMLSchema" xmlns="http://www.sonarsource.com/msbuild/integration/2015/1">
  <Property Name="sonar.host.url">http://localhost:9000</Property>
  <Property Name="sonar.exclusions">**/bin/**,**/obj/**,**/test/**</Property>
  <Property Name="sonar.cs.opencover.reportsPaths">**/coverage.opencover.xml</Property>
</SonarQubeAnalysisProperties>
```

### 集成到CI/CD流程

可以将扫描命令集成到CI/CD流程中：

```bash
# 1. 初始化扫描
SonarScanner.MSBuild.exe begin /k:"项目键" /d:sonar.host.url="服务器地址" /d:sonar.token="令牌" /d:sonar.login="用户名"

# 2. 构建项目
MSBuild.exe /t:Rebuild

# 3. 完成扫描
SonarScanner.MSBuild.exe end /d:sonar.token="令牌" /d:sonar.login="用户名"
```

## 技术支持

如需更多帮助，请参考：
- SonarQube官方文档：https://docs.sonarqube.org/
- SonarScanner for MSBuild文档：https://docs.sonarqube.org/latest/analysis/scan/sonarscanner-for-msbuild/