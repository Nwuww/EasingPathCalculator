# 🎵 曲线路径计算器 | Easing Path Calculator

[![Windows x86](https://img.shields.io/badge/platform-Windows%20x86-blue.svg)](https://github.com/Nwuww/EasingPathCalculator)
[![Version](https://img.shields.io/badge/version-1.0--release-green.svg)](https://github.com/Nwuww/EasingPathCalculator)
[![Build](https://img.shields.io/badge/build-110925__2317-orange.svg)](https://github.com/Nwuww/EasingPathCalculator)

> 为音乐游戏谱面制作提供专业的缓动路径计算解决方案

---

## ✨ 项目简介

**曲线路径计算器** 是一个专为音乐游戏谱面设计开发的工具，通过预设的缓动函数，快速计算出设定采样密度下每个采样点对应的数值，极大提升谱面制作效率。
**By**: 不吃bug的鱼鱼鱼sakanya

---

## 🚀 快速开始

### 系统要求
- Windows 操作系统 (x86架构)
- .NET Framework (根据构建要求)

### 启动程序
直接双击运行可执行文件，在命令行界面中输入 `help` 获取完整使用指引。

```bash
>>> help
```

---

## 📖 使用指南

### 🎮 基础命令

| 命令 | 功能描述 |
|------|----------|
| `help` | 显示完整帮助信息 |
| `el` | 显示缓动函数参考列表 |
| `cc` | 快速创建曲线路径 (等同于 `group create -o`) |
| `ex` | 快速导出所有路径组 (等同于 `group export all`) |
| `show` | 打开程序根目录 |

### 📊 路径组管理

```bash
# 创建路径组
group create [name] [-o]          # 创建曲线路径，-o选项可立即导出

# 查看与管理
group list                        # 列出所有已创建的曲线路径组
group remove <UID> [-q]           # 通过UID删除路径组，-q跳过确认
group remove all                  # 删除所有路径组

# 导出功能
group export <UID>                # 导出指定UID的路径组
group export all [-d]             # 导出所有路径组，-d选项按文件分隔
```

### 🔧 系统工具

```bash
# 日志管理
log debug intime                  # 实时输出调试日志到控制台
log status                        # 显示当前日志等级
log show                          # 打开日志文件夹

# 系统维护
clr log                          # 清理日志文件
clr tmp                          # 清理缓存文件
```

### 🎉 趣味命令
```bash
waht                             # 探索彩蛋
back                             # 返回上一步（理论上）
exit                             # 退出程序
```

---

## ⚠️ 重要提示

### 导出功能说明
> **注意**: 路径组导出操作会尝试自动打开输出文件或目录，在部分未测试环境下可能出现异常。

### 使用建议
- 首次使用建议输入 `help` 熟悉所有命令
- 使用 `el` 命令查看支持的缓动函数类型
- 导出前请确保目标目录有写入权限

---

## 🐛 问题反馈

在使用过程中遇到任何问题或有改进建议，欢迎通过以下方式联系：

**📧 开发者QQ**: `2973858503`  

---

## 📁 项目结构

```
EasingPathCalculator/
├── 📄 主程序文件
├── 📂 logs/                    # 日志目录
├── 📂 tmp/                     # 缓存目录
└── 📂 exports/                 # 导出文件目录
```

---

## 🛠️ 开发信息

**编译信息**:
- 版本: v1.0 release
- 架构: win-x86
- 构建时间: 110925_2317
- 开发者: 不吃bug的鱼鱼鱼sakanya

> 欢迎开发者们贡献代码或提出宝贵建议！

---

<div align="center">

**🌟 如果这个项目对你有帮助，请给个Star支持一下吧！**

*不知道README还能写什么所以先这样吧 `(*>﹏<*)′*

</div>
