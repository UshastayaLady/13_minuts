using System;

// Unity adapters resolve the shared service here; callers can supply a service explicitly.
public sealed class LocalizationBinding
{
    private readonly ILocalizationService _injectedService;
    private ILocalizationService _service;
    private Action _refresh;

    public ILocalizationService Service => _service ?? _injectedService ?? LocalizationManager.Service;

    public LocalizationBinding(ILocalizationService service = null)
    {
        _injectedService = service;
    }

    public void Connect(Action refresh)
    {
        Disconnect();
        _service = _injectedService ?? LocalizationManager.Service;
        _refresh = refresh ?? throw new ArgumentNullException(nameof(refresh));
        _service.LanguageChanged += _refresh;
        _refresh();
    }

    public void Disconnect()
    {
        if (_service != null && _refresh != null)
            _service.LanguageChanged -= _refresh;

        _service = null;
        _refresh = null;
    }
}
