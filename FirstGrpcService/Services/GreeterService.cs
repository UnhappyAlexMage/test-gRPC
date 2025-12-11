using FirstGrpcService;
using Grpc.Core;

namespace FirstGrpcService.Services
{
    public class GreeterService : Greeter.GreeterBase
    {
        private readonly ILogger<GreeterService> _logger;
        public GreeterService(ILogger<GreeterService> logger)
        {
            _logger = logger;
        }

        public override Task<HelloReply> SayHello(HelloRequest request, ServerCallContext context)
        {
            return Task.FromResult(new HelloReply
            {
                Message = "Hello " + request.Name
            });
        }
    }
    public class CityGameService : FirstGrpcService.CityGameService.CityGameServiceBase
    {
        private static readonly HashSet<string> KnownCities = new HashSet<string>
        {
            "Moskow", "Piter", "Novosib", "Ekb", "Kazan"
        };

        public override Task<CityResponse> CheckCity(CityRequest request, ServerCallContext context)
        {
            var city = request.CityName.Trim();

            if (KnownCities.Contains(city))
            {
                return Task.FromResult(new CityResponse
                {
                    IsValid = true,
                    Message = $"City \"{city}\" found."
                });
            }
            else
            {
                return Task.FromResult(new CityResponse
                {
                    IsValid = false,
                    Message = $"City \"{city}\" is not found. Game is over!"
                });
                Console.ReadLine();
            }
        }
    }
}