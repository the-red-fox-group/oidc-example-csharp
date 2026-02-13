using System.Net.Http;
using System.Net.Http.Headers;
using System.Net.Http.Json;
using System.Text.Json.Nodes;
using Microsoft.AspNetCore.Authentication;
using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Mvc;
using Microsoft.Extensions.Configuration;

namespace OidcClient.Controllers;

[ApiController]
[Route("[controller]")]
[Authorize]
public class UserInfoController : ControllerBase
{
    private readonly IHttpClientFactory _httpClientFactory;
    private readonly IConfiguration _configuration;

    public UserInfoController(IHttpClientFactory httpClientFactory, IConfiguration configuration)
    {
        _httpClientFactory = httpClientFactory;
        _configuration = configuration;
    }

    [HttpGet("me")]
    public async Task<IActionResult> Get()
    {
        var accessToken = await HttpContext.GetTokenAsync("access_token");
        if (string.IsNullOrWhiteSpace(accessToken))
        {
            return Unauthorized(new { message = "The current user is not authenticated." });
        }

        var userInfoEndpoint = _configuration["Oidc:UserInfoEndpoint"];
        if (string.IsNullOrWhiteSpace(userInfoEndpoint))
        {
            var authority = _configuration["Oidc:Authority"];
            if (string.IsNullOrWhiteSpace(authority))
            {
                return BadRequest(
                    new
                    {
                        message = "The identity provider authority must be configured before requesting user info.",
                    }
                );
            }

            userInfoEndpoint = authority.TrimEnd('/') + "/connect/userinfo";
        }

        var request = new HttpRequestMessage(HttpMethod.Get, userInfoEndpoint);
        request.Headers.Authorization = new AuthenticationHeaderValue("Bearer", accessToken);

        var client = _httpClientFactory.CreateClient("oidc");
        using var response = await client.SendAsync(request);
        if (!response.IsSuccessStatusCode)
        {
            if (response.StatusCode == System.Net.HttpStatusCode.Unauthorized)
                return Challenge();

            var body = await response.Content.ReadAsStringAsync();
            return StatusCode(
                (int)response.StatusCode,
                new { message = "Unable to retrieve user info.", detail = body }
            );
        }

        var payload = await response.Content.ReadFromJsonAsync<JsonNode>();
        if (payload is null)
        {
            return NoContent();
        }

        return Ok(payload);
    }
}
