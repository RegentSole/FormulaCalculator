using UnityEngine;

public class PhysicsCalculatorManager : MonoBehaviour
{
    [Header("Data Assets")]
    public PhysicsConstants constantsData;
    public FormulaData formulaData;

    [Header("UI Blocks")]
    public FormulaBlockController[] formulaBlocks;

    private void Start()
    {
        InitializeFormulaBlocks();
    }

    private void InitializeFormulaBlocks()
    {
        if (formulaBlocks.Length >= 5 && formulaData != null)
        {
            formulaBlocks[0].formulaText.text = formulaData.formula1;
            formulaBlocks[1].formulaText.text = formulaData.formula2;
            formulaBlocks[2].formulaText.text = formulaData.formula3;
            formulaBlocks[3].formulaText.text = formulaData.formula4;
            formulaBlocks[4].formulaText.text = formulaData.formula5;
        }
    }
}