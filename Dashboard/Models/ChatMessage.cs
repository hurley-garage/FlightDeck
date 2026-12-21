using System.ComponentModel;
using System.Runtime.CompilerServices;

namespace Dashboard.Models;

public class ChatMessage : INotifyPropertyChanged
{
    private string _text = string.Empty;
    private bool _isThinking;
    private string _thinkingStatus = "Thinking...";

    public string Role { get; set; } = string.Empty;

    public string Text
    {
        get => _text;
        set
        {
            if (_text != value)
            {
                _text = value;
                OnPropertyChanged();
            }
        }
    }

    public List<AttachmentItem> Attachments { get; set; } = new();

    public bool IsThinking
    {
        get => _isThinking;
        set
        {
            if (_isThinking != value)
            {
                _isThinking = value;
                OnPropertyChanged();
            }
        }
    }

    public string ThinkingStatus
    {
        get => _thinkingStatus;
        set
        {
            if (_thinkingStatus != value)
            {
                _thinkingStatus = value;
                OnPropertyChanged();
            }
        }
    }

    public event PropertyChangedEventHandler? PropertyChanged;
    protected void OnPropertyChanged([CallerMemberName] string? prop = null)
        => PropertyChanged?.Invoke(this, new PropertyChangedEventArgs(prop));
}