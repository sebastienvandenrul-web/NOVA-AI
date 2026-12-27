using System.Collections.ObjectModel;
using System.ComponentModel;
using System.Net.Http;
using System.Windows;
using System.Windows.Input;
using System.Windows.Media;
using Nova.Core.AI;

namespace Nova.Desktop;

/// <summary>
/// Initial chat experience for the NOVA Windows desktop host.
/// Provider configuration is read from environment variables.
/// </summary>
public partial class MainWindow : Window
{
    private const string DefaultSystemPrompt =
        "You are NOVA, a helpful personal AI assistant. Be clear, accurate, and honest about uncertainty.";

    private readonly ObservableCollection<ChatMessageView> _visibleMessages = [];
    private readonly CancellationTokenSource _windowCancellation = new();
    private HttpClient? _httpClient;
    private ChatSession? _chatSession;
    private bool _isSending;

    public MainWindow()
    {
        InitializeComponent();
        MessagesItems.ItemsSource = _visibleMessages;
        InitializeProvider();
    }

    private void InitializeProvider()
    {
        var endpoint = Environment.GetEnvironmentVariable("NOVA_AI_ENDPOINT");
        var model = Environment.GetEnvironmentVariable("NOVA_AI_MODEL");

        if (string.IsNullOrWhiteSpace(endpoint) || string.IsNullOrWhiteSpace(model))
        {
            StatusText.Text =
                "Provider not configured. Set NOVA_AI_ENDPOINT and NOVA_AI_MODEL, then restart NOVA. "
                + "NOVA_AI_API_KEY is optional for local providers.";
            AddMessage(
                "NOVA",
                "Welcome. Configure an OpenAI-compatible provider using the environment variables "
                + "NOVA_AI_ENDPOINT and NOVA_AI_MODEL. For a local Ollama-compatible endpoint, "
                + "the default address is http://127.0.0.1:11434/v1/chat/completions.",
                isUser: false);
            return;
        }

        try
        {
            _httpClient = new HttpClient
            {
                Timeout = TimeSpan.FromMinutes(3)
            };

            var provider = new OpenAiCompatibleProvider(
                _httpClient,
                new Uri(endpoint, UriKind.Absolute),
                model,
                Environment.GetEnvironmentVariable("NOVA_AI_API_KEY"));

            _chatSession = new ChatSession(provider, DefaultSystemPrompt);
            SendButton.IsEnabled = true;
            StatusText.Text = $"Connected configuration: {provider.Descriptor.DisplayName} / {model}";
            AddMessage("NOVA", "Provider configuration loaded. How can I help?", isUser: false);
        }
        catch (Exception exception) when (
            exception is ArgumentException or UriFormatException)
        {
            _httpClient?.Dispose();
            _httpClient = null;
            StatusText.Text =
                "Provider configuration is invalid. Check NOVA_AI_ENDPOINT and NOVA_AI_MODEL.";
            AddMessage(
                "NOVA",
                "I could not load the configured provider. Check the endpoint and model settings, "
                + "then restart the application.",
                isUser: false);
        }
    }

    private async void OnSendClick(object sender, RoutedEventArgs e)
    {
        await SendPromptAsync();
    }

    private async void OnPromptKeyDown(object sender, KeyEventArgs e)
    {
        if (e.Key == Key.Enter && Keyboard.Modifiers == ModifierKeys.Control)
        {
            e.Handled = true;
            await SendPromptAsync();
        }
    }

    private async Task SendPromptAsync()
    {
        var prompt = PromptTextBox.Text.Trim();

        if (prompt.Length == 0 || _isSending)
        {
            return;
        }

        if (_chatSession is null)
        {
            StatusText.Text =
                "Chat is unavailable until a valid provider endpoint and model are configured.";
            return;
        }

        PromptTextBox.Clear();
        AddMessage("You", prompt, isUser: true);

        _isSending = true;
        SendButton.IsEnabled = false;
        PromptTextBox.IsEnabled = false;
        StatusText.Text = "NOVA is thinking...";

        try
        {
            var response = await _chatSession.SendAsync(
                prompt,
                _windowCancellation.Token);

            AddMessage("NOVA", response.Text, isUser: false);
            StatusText.Text = "Ready.";
        }
        catch (OperationCanceledException) when (_windowCancellation.IsCancellationRequested)
        {
            StatusText.Text = "The request was cancelled because the application is closing.";
        }
        catch (Exception)
        {
            AddMessage(
                "NOVA",
                "The request failed. Check that the configured provider is running and that "
                + "the endpoint, model, and optional API key are correct.",
                isUser: false);
            StatusText.Text = "Request failed. Check the provider configuration and try again.";
        }
        finally
        {
            _isSending = false;
            if (!_windowCancellation.IsCancellationRequested && _chatSession is not null)
            {
                SendButton.IsEnabled = true;
                PromptTextBox.IsEnabled = true;
                PromptTextBox.Focus();
            }
        }
    }

    private void AddMessage(string role, string content, bool isUser)
    {
        _visibleMessages.Add(new ChatMessageView(
            role,
            content,
            isUser ? HorizontalAlignment.Right : HorizontalAlignment.Left,
            isUser ? new SolidColorBrush(Color.FromRgb(43, 62, 86))
                   : new SolidColorBrush(Color.FromRgb(35, 44, 58))));

        MessagesScrollViewer.ScrollToEnd();
    }

    private void OnWindowClosing(object? sender, CancelEventArgs e)
    {
        _windowCancellation.Cancel();
        _httpClient?.Dispose();
        _windowCancellation.Dispose();
    }

    private sealed record ChatMessageView(
        string Role,
        string Content,
        HorizontalAlignment Alignment,
        Brush BubbleBrush);
}
