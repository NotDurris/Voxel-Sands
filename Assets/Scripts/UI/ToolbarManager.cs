using UnityEngine;
using UnityEngine.UIElements;

public class ToolbarManager : MonoBehaviour {
  [SerializeField] private UIDocument ui;
  private VisualElement root;

  private enum SubMenus { None, Create, Destroy, Modify, Settings }
  private SubMenus currentMenu;

  private string[] menuButtonsNames = { "createBtn", "destroyBtn", "modifyBtn", "settingsBtn" };
  private string[] subMenuElementsNames = { "createVis", "destroyVis", "modifyVis", "settingsVis" };

  private Button[] menuButtons;
  private VisualElement[] subMenuElements;

  private void OnEnable() {
    root = ui.rootVisualElement;

    VisualElement menuBar = root.Q<VisualElement>("menuBar");
    VisualElement subMenuBar = root.Q<VisualElement>("subMenuBar");

    menuButtons = new Button[menuButtonsNames.Length];
    for (int i = 0; i < menuButtonsNames.Length; i++) {
      menuButtons[i] = menuBar.Q<Button>(menuButtonsNames[i]);
      int value = i;
      menuButtons[i].RegisterCallback((ClickEvent ce) => OpenSubMenu(value));
    }

    subMenuElements = new VisualElement[subMenuElementsNames.Length];
    for (int i = 0; i < subMenuElementsNames.Length; i++) {
      subMenuElements[i] = subMenuBar.Q<VisualElement>(subMenuElementsNames[i]);
      subMenuElements[i].style.display = DisplayStyle.None;
    }
  }

  private void OpenSubMenu(int selectedSubMenu) {
    bool noOpenMenu = true;
    for(int i = 0; i < subMenuElements.Length; i++) {
      if(i == selectedSubMenu && i != ((int)currentMenu - 1)) {
        menuButtons[i].AddToClassList("button_highlit");
        subMenuElements[i].style.display = DisplayStyle.Flex;
        currentMenu = (SubMenus)(i + 1);
        noOpenMenu = false;
        continue;
      }
      menuButtons[i].RemoveFromClassList("button_highlit");
      subMenuElements[i].style.display = DisplayStyle.None;
    }
    if (noOpenMenu) currentMenu = 0;
  }
}

