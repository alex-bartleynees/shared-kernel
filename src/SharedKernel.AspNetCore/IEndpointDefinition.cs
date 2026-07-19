using Microsoft.AspNetCore.Builder;

namespace SharedKernel.AspNetCore;

public interface IEndpointDefinition
{
    void RegisterEndpoints(WebApplication app);
}
