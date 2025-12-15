using UnityEngine;

[CreateAssetMenu(fileName = "FormulaData", menuName = "Physics/Formula Data")]
public class FormulaData : ScriptableObject
{
    [TextArea(3, 10)]
    public string formula1 = "F = G × (m<sub>1</sub> × m<sub>2</sub>) / r<sup>2</sup>";

    [TextArea(3, 10)]
    public string formula2 = "E<sub>p</sub> = m × g × h";

    [TextArea(3, 10)]
    public string formula3 = "p = m × v";

    [TextArea(3, 10)]
    public string formula4 = "A = F × s × cos(α)";

    [TextArea(3, 10)]
    public string formula5 = "F<sub>Арх</sub> = ρ × g × V";
}