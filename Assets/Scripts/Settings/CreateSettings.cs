using UnityEngine;

[CreateAssetMenu(fileName = "NewCreateSettings", menuName = "Settings/Create Settings")]
public class CreateSettings : ScriptableObject {
  public int creationType;

  public int creationMethod;

  public int creationShape;

  public int creationSize;
}
