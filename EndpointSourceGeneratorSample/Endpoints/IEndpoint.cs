using Microsoft.AspNetCore.Routing;

namespace EndpointSourceGeneratorSample.Endpoints;

public interface IEndpoint
{
    void MapEndpoint(IEndpointRouteBuilder app);
}
