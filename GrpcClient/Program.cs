using Grpc.Net.Client;
using FirstGrpcService;
using System;
using System.Threading.Tasks;

namespace GrpcClient
{
    class Program
    {
        static async Task Main(string[] args)
        {
            Console.WriteLine("Enter a user name: ");
            var name = Console.ReadLine();
            var input1 = new HelloRequest { Name = name };

            var channel = GrpcChannel.ForAddress("https://localhost:7061");
            var client1 = new Greeter.GreeterClient(channel);

            var reply1 = await client1.SayHelloAsync(input1);
            Console.WriteLine(reply1.Message);

            var client = new CityGameService.CityGameServiceClient(channel);
            while (true)
            {
                Console.WriteLine("10 seconds for answer!");
                Console.Write("Enter a city: ");

                static async Task<string?> ReadLineWithTimeout(int timeoutSeconds)
                {
                    var inputTask = Task.Run(() => Console.ReadLine());
                    var delayTask = Task.Delay(TimeSpan.FromSeconds(timeoutSeconds));

                    var completedTask = await Task.WhenAny(inputTask, delayTask);

                    if (completedTask == inputTask)
                    {
                        return await inputTask;
                    }
                    else
                    {
                        return null;
                    }
                }

                var input = await ReadLineWithTimeout(10);

                var reply = await client.CheckCityAsync(new CityRequest { CityName = input });

                Console.WriteLine(reply.Message);
                if (!reply.IsValid || input == null)
                {
                    Console.WriteLine("Try again.");
                    Console.ReadLine();
                    break;
                }
            }
        }
    }
}