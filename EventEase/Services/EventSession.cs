using System.Text.Json;
using EventEase.Models;
using Microsoft.JSInterop;

namespace EventEase.Services;

public sealed class EventSession(IJSRuntime js)
{
    public async Task<EventRegistrationInfo?> GetRegistrationAsync(int eventId)
    {
        var json = await js.InvokeAsync<string?>("sessionStorage.getItem", $"EventEase:registration:{eventId}");
        return json is null ? null : JsonSerializer.Deserialize<EventRegistrationInfo>(json);
    }

    public ValueTask SaveRegistrationAsync(int eventId, EventRegistrationInfo registration) =>
        js.InvokeVoidAsync("sessionStorage.setItem", $"EventEase:registration:{eventId}", JsonSerializer.Serialize(registration));
}
