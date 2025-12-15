using UnityEngine;
using UnityEngine.UI;
using TMPro;

public class FormulaBlockController : MonoBehaviour
{
    [Header("UI References")]
    public TextMeshProUGUI formulaText;
    public TMP_InputField[] inputFields;
    public Button calculateButton;
    public TextMeshProUGUI resultText;

    [Header("Formula Type")]
    public FormulaType formulaType;

    public enum FormulaType
    {
        GravitationalForce,
        PotentialEnergy,
        Momentum,
        Work,
        ArchimedesForce
    }

    private void Start()
    {
        // Set default values to 0 and make button initially non-interactable
        foreach (var inputField in inputFields)
        {
            inputField.text = "0";
            inputField.onValueChanged.AddListener(OnInputValueChanged);
        }

        calculateButton.onClick.AddListener(Calculate);
        calculateButton.interactable = AreAllInputsValid();
    }

    private void OnInputValueChanged(string text)
    {
        calculateButton.interactable = AreAllInputsValid();
    }

    private bool AreAllInputsValid()
    {
        foreach (var inputField in inputFields)
        {
            if (string.IsNullOrEmpty(inputField.text) || !float.TryParse(inputField.text, out _))
                return false;
        }
        return true;
    }

    private void Calculate()
    {
        if (!AreAllInputsValid())
        {
            resultText.text = "Invalid input!";
            return;
        }

        float result = 0f;

        try
        {
            switch (formulaType)
            {
                case FormulaType.GravitationalForce:
                    float m1 = float.Parse(inputFields[0].text);
                    float m2 = float.Parse(inputFields[1].text);
                    float r = float.Parse(inputFields[2].text);
                    result = PhysicsCalculator.CalculateGravitationalForce(m1, m2, r);
                    break;

                case FormulaType.PotentialEnergy:
                    float mass = float.Parse(inputFields[0].text);
                    float height = float.Parse(inputFields[1].text);
                    result = PhysicsCalculator.CalculatePotentialEnergy(mass, height);
                    break;

                case FormulaType.Momentum:
                    mass = float.Parse(inputFields[0].text);
                    float velocity = float.Parse(inputFields[1].text);
                    result = PhysicsCalculator.CalculateMomentum(mass, velocity);
                    break;

                case FormulaType.Work:
                    float force = float.Parse(inputFields[0].text);
                    float distance = float.Parse(inputFields[1].text);
                    float angle = float.Parse(inputFields[2].text);
                    result = PhysicsCalculator.CalculateWork(force, distance, angle);
                    break;

                case FormulaType.ArchimedesForce:
                    float density = float.Parse(inputFields[0].text);
                    float volume = float.Parse(inputFields[1].text);
                    result = PhysicsCalculator.CalculateArchimedesForce(density, volume);
                    break;
            }

            resultText.text = $"Result: {result:F4}";
        }
        catch (System.Exception e)
        {
            resultText.text = $"Error: {e.Message}";
        }
    }
}