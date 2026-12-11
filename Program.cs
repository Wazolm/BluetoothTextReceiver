using System;
using System.IO;
using System.Text;
using System.Threading;
using InTheHand.Net.Bluetooth;
using InTheHand.Net.Sockets;

namespace BluetoothReceiver
{
    internal class Program
    {
        public static void Main(string[] args)
        {
            Console.Title = "蓝牙文本接收端 - BluetoothTextReceiver";
            // 设置控制台输出编码为 UTF-8，以正确显示所有 Unicode 字符
            Console.OutputEncoding = System.Text.Encoding.UTF8;
            // 同步设置输入编码
            Console.InputEncoding = System.Text.Encoding.UTF8;
            
            Console.WriteLine("=== 蓝牙文本接收服务端 ===");
            Console.WriteLine("请确保：");
            Console.WriteLine("1. 电脑蓝牙已开启，且处于“可被发现”状态。");
            Console.WriteLine("2. 你的 Android 手机已与这台电脑完成蓝牙配对。");
            Console.WriteLine("----------------------------------------");

            // 使用标准串口服务 UUID (SPP) 创建监听器
            // 这是 Android 端 BluetoothSocket 默认会寻找的服务类型
            BluetoothListener listener = new BluetoothListener(BluetoothService.SerialPort);

            try
            {
                listener.Start();
                Console.WriteLine("[状态] 服务已启动，正在等待手机连接...");
            }
            catch (Exception ex)
            {
                Console.WriteLine($"[错误] 启动监听失败：{ex.Message}");
                Console.WriteLine("请检查电脑蓝牙是否已开启，或是否有其他程序占用了蓝牙端口。");
                return;
            }

            // 进入无限循环，持续接受新的连接
            while (true)
            {
                // AcceptBluetoothClient() 会阻塞，直到有设备连接进来
                BluetoothClient client = listener.AcceptBluetoothClient();
                Console.WriteLine($"\n[连接] 手机已连接：{client.RemoteMachineName}");

                // 为每个连接创建一个独立的线程来处理数据，避免阻塞接受新连接
                Thread clientThread = new Thread(() => HandleClient(client));
                clientThread.IsBackground = true;
                clientThread.Start();
            }
        }

        private static void HandleClient(BluetoothClient client)
        {
            // 建议使用 UTF-8 编码，以正确支持中文
            using (Stream stream = client.GetStream())
            using (StreamReader reader = new StreamReader(stream, Encoding.UTF8))
            {
                try
                {
                    string line;
                    // 按行读取（直到遇到换行符），这要求 Android 端发送时带上换行符
                    while ((line = reader.ReadLine()) != null)
                    {
                        // 将字面量 \n 替换为真正的系统换行符
                        string formattedLine = line.Replace("\\n", Environment.NewLine);
                        
                        // 打印格式化后的文本
                        Console.WriteLine($"[收到文本]");
                        Console.WriteLine(formattedLine);
                        Console.WriteLine("--------------------");
                    }
                }
                catch (IOException)
                {
                    // 手机正常断开连接时，可能触发 IOException，属于正常现象
                    Console.WriteLine("[连接] 手机已断开。");
                }
                catch (Exception ex)
                {
                    Console.WriteLine($"[错误] 接收数据时出错：{ex.Message}");
                }
            }
        }
    }
}