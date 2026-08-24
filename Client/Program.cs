using System;
using System.Net.Sockets;
using System.Text;
using ConsoleApp1.Client.NetworkInfrastructure;
using ConsoleApp1.NetworkController;
using ConsoleApp1.KeyController;
using ConsoleApp1.Shared.ShallowModel;
using ConsoleApp1.View;

namespace ConsoleApp1.Client
{
    class Program
    {
        private string? _serverIp;
        private int _serverPort = 8080;

        public async Task Run(string ip, int port)
        {
            Shared.ShallowModel.GameState gameState = new Shared.ShallowModel.GameState();
            Render render = new Render(gameState);
            LogRenderer logRenderer = new LogRenderer(Render.ConsoleLock);
            DeserialisingDtoFactory deserialisingDtoFactory = new DeserialisingDtoFactory(gameState, render, logRenderer);
            
            _serverIp = ip;
            _serverPort = port;
            
            Console.Title = "Dungeon Conquerer Client";
            Console.WriteLine("--- Łączenie z serwerem ---");
            Console.OutputEncoding = System.Text.Encoding.UTF8;
            Console.CursorVisible = false;
            try
            {
                using var client = new TcpClient();
                await client.ConnectAsync(_serverIp, _serverPort);
                KeyController.KeyController keyController = new KeyController.KeyController(client, render, logRenderer, gameState);
                NetworkReader networkReader = new NetworkReader(client, deserialisingDtoFactory);
                List<Task> tasks = new List<Task>();
                tasks.Add(networkReader.ReadLoop());
                tasks.Add(Task.Factory.StartNew(() => keyController.Run(), TaskCreationOptions.LongRunning));
                await Task.WhenAll(tasks);
            }
            catch (Exception ex)
            {
                Console.ForegroundColor = ConsoleColor.Red;
                Console.WriteLine($"\nBłąd: {ex.Message}");
                Console.ResetColor();
            }

            Console.WriteLine("\nRozłączono. Naciśnij dowolny klawisz, aby zamknąć...");
            Console.ReadKey();
        }
    }
}