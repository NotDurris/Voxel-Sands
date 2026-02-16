using UnityEngine;

[CreateAssetMenu(fileName = "NewModifySettings", menuName = "Settings/Modify Settings")]
public class ModifySettings : ScriptableObject {
  public int modifyType;

  public int modifyStrength;

  public int modifyScale;
}
