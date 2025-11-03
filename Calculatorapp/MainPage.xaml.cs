namespace Calculatorapp;

public partial class MainPage : ContentPage
{
    string currentEntry = "";
    string operatorEntry = "";
    double firstNumber = 0;
    double secondNumber = 0;
    bool isNewEntry = false;

    public MainPage()
    {
        InitializeComponent();
    }

    // ✅ Numbers (0–9, .)
    void OnNumberClicked(object sender, EventArgs e)
    {
        var button = (Button)sender;
        string value = button.Text;

        if (isNewEntry)
        {
            currentEntry = "";
            isNewEntry = false;
        }

        if (value == "." && currentEntry.Contains("."))
            return;

        currentEntry += value;
        ExpressionEntry.Text += value;
        ResultLabel.Text = currentEntry;
    }

    // ✅ Operators (+, −, ×, ÷, %)
    void OnOperatorClicked(object sender, EventArgs e)
    {
        var button = (Button)sender;
        string op = button.Text;

        if (!double.TryParse(currentEntry, out firstNumber))
            return;

        operatorEntry = op;
        ExpressionEntry.Text = $"{firstNumber} {op}";
        currentEntry = "";
    }

    // ✅ Equals (=)
    void OnEqualsClicked(object sender, EventArgs e)
    {
        if (!double.TryParse(currentEntry, out secondNumber))
            return;

        double result = 0;

        switch (operatorEntry)
        {
            case "+": result = firstNumber + secondNumber; break;
            case "−": result = firstNumber - secondNumber; break;
            case "×": result = firstNumber * secondNumber; break;
            case "÷": result = secondNumber != 0 ? firstNumber / secondNumber : 0; break;
            case "%": result = firstNumber % secondNumber; break;
        }

        ExpressionEntry.Text = $"{firstNumber} {operatorEntry} {secondNumber}";
        ResultLabel.Text = result.ToString();
        currentEntry = result.ToString();
        isNewEntry = true;
    }

    // ✅ Clear (C)
    void OnClearClicked(object sender, EventArgs e)
    {
        currentEntry = "";
        operatorEntry = "";
        firstNumber = 0;
        secondNumber = 0;
        ExpressionEntry.Text = "";
        ResultLabel.Text = "0";
    }

    // ✅ Plus/Minus (+/-)
    void OnPlusMinusClicked(object sender, EventArgs e)
    {
        if (double.TryParse(currentEntry, out double value))
        {
            value *= -1;
            currentEntry = value.ToString();
            ResultLabel.Text = currentEntry;
        }
    }

    // ✅ Press animation + vibration
    async void OnButtonPressed(object sender, EventArgs e)
    {
        HapticFeedback.Default.Perform(HapticFeedbackType.Click); // Android vibration
        var button = (Button)sender;
        await button.ScaleTo(0.9, 50, Easing.CubicIn);
        await button.ScaleTo(1, 50, Easing.CubicOut);
    }
}
