using Microsoft.AspNetCore.Builder;
using Microsoft.AspNetCore.Http;
using Microsoft.AspNetCore.Routing;

namespace EndpointSourceGeneratorSample.Endpoints;

[Endpoint]
internal class TestEndpoint : IEndpoint
{
    public void MapEndpoint(IEndpointRouteBuilder app)
    {
        app.MapPut("test", () => "Hello!")
            .WithTags("Test");
    }
}
