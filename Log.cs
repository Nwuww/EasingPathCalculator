/*
Log.cs 使用文档

基本用法
// 输出不同级别的日志
Log.Normal("程序启动成功");
Log.Warning("磁盘空间不足");
Log.Debug($"计算完成，结果: {result}");
Log.Fatal("无法连接到数据库");

// 设置日志级别
Log.SetLevel(LogLevel.DEBUG);          // 设置为调试模式
Log.SetLevel(LogLevel.DEBUG, true);    // 设置为调试模式并实时输出
Log.SetLevel(LogLevel.WARNING);        // 设置为警告模式


日志级别说明
NORMAL: 普通信息，程序正常运行时的信息

WARNING: 警告信息，可能有问题但不影响程序运行

FATAL: 严重错误，程序可能无法继续运行

DEBUG: 调试信息，用于开发和排查问题


命令用法
>>> log status          # 查看当前日志状态
>>> log normal          # 设置为普通级别
>>> log warning         # 设置为警告级别  
>>> log debug           # 设置为调试级别（不实时输出）
>>> log debug intime    # 设置为调试级别并实时输出到控制台


特性
自动文件记录: 所有日志自动保存到 logs/log_yyyyMMdd.txt 文件

彩色输出: 不同级别的日志在控制台显示不同颜色

实时模式: DEBUG + intime 模式下所有日志实时显示

错误处理: 文件写入失败时仍会输出到控制台

线程安全: 适合多线程环境使用
 */
using System;
using System.Collections.Generic;
using System.IO;
using System.Text;

namespace EasingPathPositionCalculator;

public enum LogLevel
{
    DEBUG,     // 0 - 最详细
    NORMAL,    // 1
    WARNING,   // 2  
    FATAL      // 3 - 最严重
}
public static class Log
{
    private static LogLevel _currentLevel = LogLevel.WARNING;
    private static bool _debugRealtime = false;
    private static readonly StringBuilder _logBuffer = new();
    private static readonly object _lockObject = new();
    private static string _logFilePath;

    static Log()
    {
        InitializeLogSystem();
    }

    private static void InitializeLogSystem()
    {
        try
        {
            // 获取应用程序基目录
            string baseDirectory = AppDomain.CurrentDomain.BaseDirectory;
            // Console.WriteLine($"[Log Init] Base directory: {baseDirectory}");

            // 创建日志目录
            string logDir = Path.Combine(baseDirectory, "log");
            // Console.WriteLine($"[Log Init] Log directory: {logDir}");

            if (!Directory.Exists(logDir))
            {
                Directory.CreateDirectory(logDir);
                // Console.WriteLine($"[日志初始化] 创建日志目录: {logDir}");
            }

            // 创建唯一的日志文件名
            string timestamp = DateTime.Now.ToString("yyyyMMdd_HHmmss");
            int processId = System.Diagnostics.Process.GetCurrentProcess().Id;
            _logFilePath = Path.Combine(logDir, $"log_{DateTime.Now:yyyyMMdd}_{processId}_{timestamp}.txt");

            // Console.WriteLine($"[日志初始化] 日志路径: {_logFilePath}");

            // 测试文件写入权限
            File.WriteAllText(_logFilePath, $"[{DateTime.Now:yyyy-MM-dd HH:mm:ss}] Log system initialized\n");
            // Console.WriteLine($"[Log Init] File write test successful");

            // 注册退出事件
            AppDomain.CurrentDomain.ProcessExit += (s, e) =>
            {
                Console.WriteLine($"[日志] 进程退出，日志已刷新");
                FlushLogs();
            };

            AppDomain.CurrentDomain.UnhandledException += (s, e) =>
            {
                Console.WriteLine($"[日志] 异常行为, 日志已刷新");
                FlushLogs();
            };

            Normal("日志初始化完成");
        }
        catch (Exception ex)
        {
            // 如果初始化失败，使用备用方案
            Console.WriteLine($"[日志] 日志初始化失败: {ex.Message}");
            SetupFallbackLogging();
        }
    }

    private static void SetupFallbackLogging()
    {
        try
        {
            // 备用方案：使用临时文件
            string tempFile = Path.GetTempFileName();
            _logFilePath = Path.ChangeExtension(tempFile, ".txt");
            Console.WriteLine($"[日志] 使用临时文件: {_logFilePath}");

            Normal("日志系统使用备用方案初始化");
        }
        catch (Exception ex)
        {
            Console.WriteLine($"[日志] 备用方案初始化失败: {ex.Message}");
            _logFilePath = null; // 将无法写入文件
        }
    }

    public static void SetLevel(LogLevel level, bool realtime = false)
    {
        _currentLevel = level;
        _debugRealtime = realtime;
        Normal($"日志级别已设置为: {level}{(realtime ? " (实时模式)" : "")}");
        Console.WriteLine($"日志级别已设置为: {level}{(realtime ? " (实时模式)" : "")}");
    }

    public static void Normal(string message)
    {
        WriteLog(LogLevel.NORMAL, message);
    }

    public static void Warning(string message)
    {
        WriteLog(LogLevel.WARNING, message);
    }

    public static void Fatal(string message)
    {
        WriteLog(LogLevel.FATAL, message);
        FlushLogs(); // 严重错误立即刷新
    }

    public static void Debug(string message)
    {
        WriteLog(LogLevel.DEBUG, message);
    }

    private static void WriteLog(LogLevel level, string message)
    {
        lock (_lockObject)
        {
            // 检查日志级别是否应该输出
            if (level < _currentLevel && level != LogLevel.FATAL)
                return;

            string timestamp = DateTime.Now.ToString("yyyy-MM-dd HH:mm:ss.fff");
            string logMessage = $"[{timestamp}] [{level}] {message}";

            // 添加到缓冲区
            _logBuffer.AppendLine(logMessage);

            // 实时输出到控制台
            if (ShouldOutputToConsole(level))
            {
                ConsoleColor originalColor = Console.ForegroundColor;
                Console.ForegroundColor = GetConsoleColor(level);
                Console.WriteLine(logMessage);
                Console.ForegroundColor = originalColor;
            }

            // 缓冲区达到一定大小时自动刷新
            if (_logBuffer.Length > 1024) // 1KB 就刷新，更安全
            {
                FlushLogs();
            }
        }
    }

    public static void FlushLogs()
    {
        lock (_lockObject)
        {
            if (_logBuffer.Length > 0 && _logFilePath != null)
            {
                try
                {
                    File.AppendAllText(_logFilePath, _logBuffer.ToString(), Encoding.UTF8);
                    // Console.WriteLine($"[日志刷新] {_logBuffer.Length} bytes => {_logFilePath}");
                    _logBuffer.Clear();
                }
                catch (Exception ex)
                {
                    Console.WriteLine($"[日志刷新] 刷新尝试失败: {ex.Message}");
                    // 保留缓冲区内容，下次尝试
                }
            }
            else if (_logFilePath == null)
            {
                Console.WriteLine($"[日志刷新] 日志路径异常, buffer size: {_logBuffer.Length}");
            }
        }
    }

    private static bool ShouldOutputToConsole(LogLevel level)
    {
        return level == LogLevel.FATAL ||
               (_currentLevel == LogLevel.DEBUG && _debugRealtime);
    }

    private static ConsoleColor GetConsoleColor(LogLevel level)
    {
        return level switch
        {
            LogLevel.NORMAL => ConsoleColor.White,
            LogLevel.WARNING => ConsoleColor.Yellow,
            LogLevel.FATAL => ConsoleColor.Red,
            LogLevel.DEBUG => ConsoleColor.Gray,
            _ => ConsoleColor.White
        };
    }

    public static string GetCurrentStatus()
    {
        return $"当前日志级别: {_currentLevel}, 实时模式: {_debugRealtime}, 缓冲大小: {_logBuffer.Length} bytes, 文件: {_logFilePath ?? "None"}";
    }

    // 手动强制刷新日志（可以在关键位置调用）
    public static void ForceFlush()
    {
        FlushLogs();
    }
}