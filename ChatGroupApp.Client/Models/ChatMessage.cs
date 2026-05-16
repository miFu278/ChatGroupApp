using System.Collections.Generic;
using System.Text.Json.Serialization;

namespace ChatGroupApp.Client.Models;

public class ChatMessage
{
    [JsonPropertyName("type")]
    public string Type { get; set; } = string.Empty;

    [JsonPropertyName("username")]
    public string? Username { get; set; }

    [JsonPropertyName("password")]
    public string? Password { get; set; }

    [JsonPropertyName("group")]
    public string? Group { get; set; }

    [JsonPropertyName("content")]
    public string? Content { get; set; }

    [JsonPropertyName("timestamp")]
    public string? Timestamp { get; set; }

    [JsonPropertyName("success")]
    public bool? Success { get; set; }

    [JsonPropertyName("message")]
    public string? Message { get; set; }

    [JsonPropertyName("groups")]
    public List<string>? Groups { get; set; }

    [JsonPropertyName("users")]
    public List<string>? Users { get; set; }

    [JsonPropertyName("messages")]
    public List<ChatMessage>? Messages { get; set; }
}

/// <summary>Display model for a single chat bubble.</summary>
public class ChatBubble
{
    public string Username { get; set; } = "";
    public string Content  { get; set; } = "";
    public string Timestamp { get; set; } = "";
    public bool IsMyMessage { get; set; }
    public bool IsSystem   { get; set; }

    // Avatar letter (first char of username)
    public string AvatarLetter => string.IsNullOrEmpty(Username) ? "?" : Username[..1].ToUpper();
}
