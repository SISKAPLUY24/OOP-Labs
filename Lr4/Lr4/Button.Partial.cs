using System;

// --- Button (partial) ---
partial class Button : ControlElement
{
    public string Caption { get; private set; }
    public ElementState CurrentState { get; private set; } // Используем перечисление

    public Button(string id, string caption, GeometricFigure icon = null) : base(id, icon)
    {
        Caption = caption ?? throw new ArgumentNullException(nameof(caption), "Caption cannot be null");
        CurrentState = ElementState.Normal;
    }

    public override void Show()
    {
        Console.WriteLine($"{Id}: Button \"{Caption}\" [State: {CurrentState}]");
    }

    public override void Input(string data)
    {
        if (string.IsNullOrEmpty(data))
            throw new ArgumentException("Input data cannot be null or empty", nameof(data));

        if (data.Equals("click", StringComparison.OrdinalIgnoreCase))
        {
            Console.WriteLine($"Button {Id} clicked! Caption = \"{Caption}\"");
            CurrentState = ElementState.Pressed;
        }
        else if (data.Equals("hover", StringComparison.OrdinalIgnoreCase))
        {
            CurrentState = ElementState.Hover;
        }
        else if (data.Equals("normal", StringComparison.OrdinalIgnoreCase))
        {
            CurrentState = ElementState.Normal;
        }
        else
        {
            throw new UIException($"Unknown command: {data}", Id, "Input");
        }
    }

    public override void Resize(double factor)
    {
        if (factor <= 0)
            throw new InvalidInitializationException("Resize factor must be positive", "factor", Id);

        if (Icon is Circle c)
            c.Resize(factor);
    }

}