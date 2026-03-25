namespace CalculatorApp; // Change this to match your project's namespace if different

public partial class MainPage : ContentPage
{
    private double result = 0;
    private string currentEntry = "0";
    private string mathOperator = "";
    private bool isNewEntry = true;

    public MainPage()
    {
        InitializeComponent();
    }

    private void OnNumberClicked(object sender, EventArgs e)
    {
        Button button = (Button)sender;
        string pressed = button.Text;

        // If it's a new entry or currently at 0, replace the screen text
        if (currentEntry == "0" || isNewEntry)
        {
            currentEntry = pressed;
            isNewEntry = false;
        }
        else
        {
            // Otherwise, append the number
            currentEntry += pressed;
        }

        DisplayLabel.Text = currentEntry;
    }

    private void OnDecimalClicked(object sender, EventArgs e)
    {
        if (isNewEntry)
        {
            currentEntry = "0.";
            isNewEntry = false;
        }
        else if (!currentEntry.Contains("."))
        {
            currentEntry += ".";
        }
        DisplayLabel.Text = currentEntry;
    }

    private void OnClearClicked(object sender, EventArgs e)
    {
        result = 0;
        currentEntry = "0";
        mathOperator = "";
        isNewEntry = true;
        DisplayLabel.Text = "0";
    }

    private void OnDeleteClicked(object sender, EventArgs e)
    {
        if (isNewEntry) return;

        if (currentEntry.Length > 1)
        {
            // Remove the last character
            currentEntry = currentEntry.Substring(0, currentEntry.Length - 1);
        }
        else
        {
            currentEntry = "0";
            isNewEntry = true;
        }
        DisplayLabel.Text = currentEntry;
    }

    private void OnOperatorClicked(object sender, EventArgs e)
    {
        Button button = (Button)sender;
        string newOperator = button.Text;

        // If the user was typing a number, calculate the intermediate result first
        if (!isNewEntry)
        {
            CalculateCurrent();
            isNewEntry = true;
        }

        // Store the operator for the NEXT calculation
        mathOperator = newOperator;
    }

    private void OnCalculateClicked(object sender, EventArgs e)
    {
        if (!isNewEntry)
        {
            CalculateCurrent();
            isNewEntry = true;
            mathOperator = ""; // Reset operator after final calculation
        }
    }

    private void CalculateCurrent()
    {
        if (double.TryParse(currentEntry, out double currentNumber))
        {
            if (string.IsNullOrEmpty(mathOperator))
            {
                result = currentNumber;
            }
            else
            {
                switch (mathOperator)
                {
                    case "+": result += currentNumber; break;
                    case "-": result -= currentNumber; break;
                    case "x": result *= currentNumber; break;
                    case "/":
                        if (currentNumber != 0)
                        {
                            result /= currentNumber;
                        }
                        else
                        {
                            DisplayLabel.Text = "Error";
                            currentEntry = "0";
                            isNewEntry = true;
                            mathOperator = "";
                            return; // Stop calculation on divide by zero
                        }
                        break;
                }
            }

            // Update state with the new result
            currentEntry = result.ToString();
            DisplayLabel.Text = currentEntry;
        }
    }
}