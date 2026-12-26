# Unity 6.7 — UI Module Reference

**Last verified:** 2026-12-27 against 6000.7.1f1
**Installed:** UI Toolkit (built in) and uGUI 2.7.0

---

## Which system

| Need | UI Toolkit | uGUI |
|------|-----------|------|
| Menus, HUD, lists | Yes, with styling and data binding | Yes |
| World-space UI | Yes | Yes |
| World-space UI affected by lights | No | Yes |
| 3D objects inside the UI | No | Yes |
| Custom gamepad navigation order in the Inspector | No | Yes |
| Animation Clips and Timeline | Yes | Yes |
| Transitions, filters, SVG | Yes | No |

Both are supported. uGUI is **not** deprecated. Use one system per screen.
IMGUI is not recommended for new projects.

### Changes to know

- `UxmlFactory` and `UxmlTraits` are removed. Custom controls use attributes:

```csharp
[UxmlElement]
public partial class OrderCard : VisualElement {
    [UxmlAttribute] public string dish { get; set; }
}
```

- Theme style sheets now override built-in styles regardless of specificity (6.7).
- `VisualElement.transform` is obsolete. Use `style.translate`, `rotate`, `scale`.
- World space: set `Render Mode` to World Space in Panel Settings.

---

## UI Toolkit (Modern UI)

### Setup UI Document

1. Create UXML (UI structure):
   - `Assets > Create > UI Toolkit > UI Document`
2. Create USS (styling):
   - `Assets > Create > UI Toolkit > StyleSheet`
3. Add to scene:
   - `GameObject > UI Toolkit > UI Document`
   - Assign UXML to `UIDocument > Source Asset`

---

### UXML (UI Structure)

```xml
<!-- MainMenu.uxml -->
<ui:UXML xmlns:ui="UnityEngine.UIElements">
    <ui:VisualElement class="container">
        <ui:Label text="Main Menu" class="title" />
        <ui:Button name="play-button" text="Play" />
        <ui:Button name="settings-button" text="Settings" />
        <ui:Button name="quit-button" text="Quit" />
    </ui:VisualElement>
</ui:UXML>
```

---

### USS (Styling)

```css
/* MainMenu.uss */
.container {
    flex-direction: column;
    align-items: center;
    justify-content: center;
    width: 100%;
    height: 100%;
    background-color: rgb(30, 30, 30);
}

.title {
    font-size: 48px;
    color: white;
    margin-bottom: 20px;
}

Button {
    width: 200px;
    height: 50px;
    margin: 10px;
    font-size: 24px;
}

Button:hover {
    background-color: rgb(100, 150, 200);
}
```

---

### C# Scripting (UI Toolkit)

```csharp
using UnityEngine;
using UnityEngine.UIElements;

public class MainMenu : MonoBehaviour {
    void OnEnable() {
        var root = GetComponent<UIDocument>().rootVisualElement;

        // Query elements by name
        var playButton = root.Q<Button>("play-button");
        var settingsButton = root.Q<Button>("settings-button");
        var quitButton = root.Q<Button>("quit-button");

        // Register callbacks
        playButton.clicked += OnPlayClicked;
        settingsButton.clicked += OnSettingsClicked;
        quitButton.clicked += Application.Quit;
    }

    void OnPlayClicked() {
        Debug.Log("Play clicked");
        // Load game scene
    }

    void OnSettingsClicked() {
        Debug.Log("Settings clicked");
        // Open settings menu
    }
}
```

---

### Common UI Elements

```csharp
// Label (text display)
var label = root.Q<Label>("score-label");
label.text = "Score: 100";

// Button
var button = root.Q<Button>("submit-button");
button.clicked += OnSubmit;

// TextField (text input)
var textField = root.Q<TextField>("name-input");
string playerName = textField.value;

// Toggle (checkbox)
var toggle = root.Q<Toggle>("music-toggle");
bool isMusicEnabled = toggle.value;

// Slider
var slider = root.Q<Slider>("volume-slider");
float volume = slider.value; // 0-1

// DropdownField (dropdown menu)
var dropdown = root.Q<DropdownField>("difficulty-dropdown");
dropdown.choices = new List<string> { "Easy", "Normal", "Hard" };
dropdown.value = "Normal";
```

---

### Dynamic UI Creation (No UXML)

```csharp
void CreateUI() {
    var root = GetComponent<UIDocument>().rootVisualElement;

    // Create elements
    var container = new VisualElement();
    container.AddToClassList("container");

    var label = new Label("Hello, UI Toolkit!");
    var button = new Button(() => Debug.Log("Clicked")) { text = "Click Me" };

    container.Add(label);
    container.Add(button);
    root.Add(container);
}
```

---

### USS Flexbox Layout

```css
/* Horizontal layout */
.horizontal {
    flex-direction: row;
}

/* Vertical layout (default) */
.vertical {
    flex-direction: column;
}

/* Center children */
.centered {
    align-items: center;
    justify-content: center;
}

/* Spacing */
.spaced {
    justify-content: space-between;
}
```

---

## uGUI (Canvas)

### Basic Setup

```csharp
// GameObject > UI > Canvas (creates Canvas, EventSystem)

// UI Elements:
// - Text (use TextMeshPro instead)
// - Button
// - Image
// - Slider
// - Toggle
// - InputField
```

---

### UGUI Scripting

```csharp
using UnityEngine;
using UnityEngine.UI;
using TMPro; // TextMeshPro

public class CanvasUI : MonoBehaviour {
    public TextMeshProUGUI scoreText;
    public Button playButton;
    public Slider volumeSlider;

    void Start() {
        // Update text
        scoreText.text = "Score: 100";

        // Button click
        playButton.onClick.AddListener(OnPlayClicked);

        // Slider value changed
        volumeSlider.onValueChanged.AddListener(OnVolumeChanged);
    }

    void OnPlayClicked() {
        Debug.Log("Play clicked");
    }

    void OnVolumeChanged(float value) {
        AudioListener.volume = value;
    }
}
```

---

### TextMeshPro (Better Text Rendering)

```csharp
// Install: Window > TextMeshPro > Import TMP Essential Resources

// Use TMP_Text instead of Unity's Text component
using TMPro;

public TextMeshProUGUI tmpText;
tmpText.text = "High Quality Text";
tmpText.fontSize = 24;
tmpText.color = Color.white;
```

---

## Canvas Settings (UGUI)

### Render Modes

```csharp
// Screen Space - Overlay: UI rendered on top of everything (no camera needed)
// Screen Space - Camera: UI rendered by specific camera (allows effects)
// World Space: UI in 3D world (e.g., floating health bars)
```

### Canvas Scaler (Responsive UI)

```csharp
// UI Scale Mode:
// - Constant Pixel Size: UI elements have fixed pixel size
// - Scale With Screen Size: UI scales based on reference resolution (RECOMMENDED)
// - Constant Physical Size: UI elements have fixed physical size (cm)

// Example: Scale With Screen Size
// Reference Resolution: 1920x1080
// Screen Match Mode: Match Width Or Height (0.5 = balanced)
```

---

## Layout Groups (UGUI)

### Horizontal Layout Group

```csharp
// Auto-arranges children horizontally
// Add: GameObject > Add Component > Horizontal Layout Group
```

### Vertical Layout Group

```csharp
// Auto-arranges children vertically
```

### Grid Layout Group

```csharp
// Arranges children in a grid
```

---

## Data Binding (UI Toolkit)

```csharp
public class HudModel : INotifyBindablePropertyChanged {
    public event System.EventHandler<BindablePropertyChangedEventArgs> propertyChanged;
    int coins;

    [Unity.Properties.CreateProperty]
    public int Coins {
        get => coins;
        set {
            if (coins == value) return;
            coins = value;
            propertyChanged?.Invoke(this, new BindablePropertyChangedEventArgs(nameof(Coins)));
        }
    }
}
```

Set `root.dataSource = model` and bind `Coins` in UI Builder.

---

## Common Patterns

### Health Bar (UI Toolkit)

```csharp
var healthBar = root.Q<VisualElement>("health-bar");
healthBar.style.width = new StyleLength(new Length(healthPercent, LengthUnit.Percent));
```

### Health Bar (UGUI)

```csharp
public Image healthBarImage;

void UpdateHealth(float percent) {
    healthBarImage.fillAmount = percent; // 0-1
}
```

---

### Fade (UI Toolkit)

Use a USS transition and toggle a class. No coroutine is needed.

```css
.panel { opacity: 1; transition: opacity 0.3s; }
.panel--hidden { opacity: 0; }
```

```csharp
panel.EnableInClassList("panel--hidden", hidden);
```

An element with opacity 0 still receives clicks. Set `pickingMode` to `Ignore` or
`style.display` to `None` when it is hidden.

---

## Debugging

### UI Toolkit Debugger
- `Window > UI Toolkit > Debugger`
- Inspect element hierarchy, styles, layout

### UGUI Event System Debugger
- Select EventSystem in Hierarchy
- Inspector shows active input module, raycast info

---

## Sources
- https://docs.unity3d.com/6000.7/Documentation/Manual/UIElements.html
- Offline manual: `UI-system-compare.html`, `UpgradeGuideUnity66.html`, `UpgradeGuideUnity67.html`
- https://docs.unity3d.com/Packages/com.unity.ugui@2.7/manual/index.html
