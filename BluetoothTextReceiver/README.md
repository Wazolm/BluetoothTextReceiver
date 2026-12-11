# BluetoothTextReceiver (BTR)

一款极简、轻量级的 Windows 蓝牙文本接收工具。基于经典蓝牙 (SPP) 协议，专为接收手机端发送的纯文本而生。使用 C# / .NET 8 编写，运行时资源占用极低。

搭配配套的 Android 发送端 [BluetoothTextSender (BTS)](https://github.com/你的用户名/BluetoothTextSender) 使用。

## 功能特性

- **极简轻量**：纯控制台应用，运行时内存占用极小，适合在后台默默监听。
- **支持多行文本**：智能识别手机端发送的转义符，自动将其替换为系统换行符，实现多行文本的完美打印。
- **UTF-8 特殊字符支持**：强制指定控制台编码与输入流为 UTF-8，解决各类特殊符号（如 `∀`、`･` 等）显示为问号的问题。
- **标准 SPP 协议**：使用标准串口 UUID（`00001101-0000-1000-8000-00805F9B34FB`），无需额外配置即可与各类设备建立连接。
- **支持单文件发布**：可通过 .NET 官方工具打包成单个 `.exe` 文件，无需安装，复制即用，甚至可以直接添加自定义图标。

## 运行要求

- **操作系统**：Windows 10 / 11 (64 位)。
- **硬件要求**：电脑需具备蓝牙功能（内置或 USB 蓝牙适配器）。
- **前置条件**：电脑已开启蓝牙，且已在系统设置中与手机完成**蓝牙配对**。

## 快速开始

1. 下载或自行编译本项目的 Release 版本。
2. 双击运行 `BluetoothTextReceiver.exe`，控制台会提示“服务已启动，正在等待手机连接...”。
3. 确保手机端已与电脑配对，并在手机端点击发送文本。
4. 控制台将实时打印接收到的文本。如果发送了多行文本，控制台会以分割线隔开并完整打印。

## 技术栈

- **语言**：C# / .NET 8
- **通信库**：`InTheHand.Net.Bluetooth` (32feet.NET)
- **协议**：Bluetooth RFCOMM (SPP)

## 相关项目

- [BluetoothTextSender (BTS)](https://github.com/Wazolm/BluetoothTextSender) - 配套的 Android 蓝牙文本发送端应用。

## 开源协议

本项目采用 [MIT License](LICENSE) 协议。