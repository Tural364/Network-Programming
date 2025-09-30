using System.Diagnostics;
using System.Net;
using System.Net.Sockets;
using System.Text.Json;
using Task_Manager_Server_Side;

var ip = IPAddress.Parse("127.0.0.1");
var port = 27001;

var listener = new TcpListener(ip, port);
listener.Start();

while (true)
{
    var client = listener.AcceptTcpClient();
    var stream = client.GetStream();
    var bw = new BinaryWriter(stream);
    var br = new BinaryReader(stream);

    while (true)
    {
        var input = br.ReadString();
        Console.WriteLine(input);
        var command = JsonSerializer.Deserialize<Command>(input);
        switch (command!.Text)
        {
            case Command.ProccessList:
                var processes = Process.GetProcesses();
                var processNames = JsonSerializer.Serialize(processes.Select(p => p.ProcessName));
                bw.Write(processNames);
                break;
            case Command.Run:
                var process = Process.Start(command.Param!);
                bw.Write($"{process.ProcessName} started");
                break;
            case Command.Kill:
                try
                {
                    if (string.IsNullOrWhiteSpace(command.Param))
                    {
                        bw.Write("Process name not specified.");
                        break;
                    }
                    var processesToKill = Process.GetProcessesByName(command.Param);

                    if (processesToKill.Length == 0)
                    {
                        bw.Write($"Process '{command.Param}' not found.");
                    }
                    else
                    {
                        foreach (var p in processesToKill)
                        {
                            p.Kill();
                        }
                        bw.Write($"Process '{command.Param}' successfully terminated.");
                    }
                }
                catch (Exception ex)
                {
                    bw.Write($"Terminating process: {ex.Message}");
                }
                break;
        }

    }
}