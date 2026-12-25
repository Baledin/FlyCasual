using System;
using System.Collections.Generic;
using System.Linq;
using System.Reflection;
using UnityEngine;
using UnityEngine.UI;

public class Console : MonoBehaviour
{

    private static bool isAlreadyInitialized;
    private static float totalLogEntryHeight;
    private static GameObject ConsoleOutput;
    private static GameObject ConsoleWindow;
    private static readonly int LOG_ENTRY_MARGIN = 10;

    public static bool IsActive
    {
        get { return ConsoleWindow.activeSelf; }
        set { ConsoleWindow.SetActive(value); }
    }

    /// <summary>
    /// Player is typing a text, so keys must not control the game
    /// </summary>
    public static bool IsKeyboardUsed => IsActive || ErrorReporter.IsFormOpen;

    public class LogEntry
    {
        public string Text;
        public float CalculatedPrefferedHeight;

        public LogEntry(string text)
        {
            Text = text;
        }
    }

    private static List<LogEntry> logs;
    public static List<LogEntry> Logs
    {
        get { return logs; }
        private set { logs = value; }
    }

    private static Dictionary<string, GenericCommand> availableCommands;
    public static Dictionary<string, GenericCommand> AvailableCommands
    {
        get { return availableCommands; }
        private set { availableCommands = value; }
    }


    private void Start()
    {
        Application.logMessageReceived += ProcessUnityLog;

        InitializeCommands();
    }

    private void InitializeCommands()
    {
        AvailableCommands = new Dictionary<string, GenericCommand>();

        List<Type> typelist = Assembly.GetExecutingAssembly().GetTypes()
            .Where(t => String.Equals(t.Namespace, "CommandsList", StringComparison.Ordinal))
            .ToList();

        foreach (var type in typelist)
        {
            if (type.MemberType == MemberTypes.NestedType) continue;
            System.Activator.CreateInstance(type);
        }

        AvailableCommands = AvailableCommands.OrderBy(n => n.Key).ToDictionary(n => n.Key, n => n.Value);
    }

    private static void InitializeLogs()
    {
        Logs = new List<LogEntry>();
    }

    public static void Write(string text, bool isBold = false, string color = "")
    {
        if (Logs == null) InitializeLogs();

        SessionLog.Write("GAME", text);

        string logString = text;
        if (isBold) logString = "<b>" + logString + "</b>";
        if (color != "") logString = "<color=" + color + ">" + logString + "</color>";

        LogEntry logEntry = new LogEntry(logString + "\n");
        Logs.Add(logEntry);

        ShowLogEntry(logEntry);
    }

    private void ProcessUnityLog(string logString, string stackTrace, LogType type)
    {
        if (type == LogType.Error || type == LogType.Exception)
        {
            if (IsHiddenError(logString)) return;

            SessionLog.Write("ERROR", $"{type} during command #{GameController.CommandsExecuted}, {GetGameState()}");

            if (!DebugManager.ErrorIsAlreadyReported)
            {
                DebugManager.ErrorIsAlreadyReported = true;
                if (DebugManager.ReleaseVersion) Telemetry.GameError(logString, stackTrace, type);
            }

            if (ErrorReporter.Instance != null)
            {
                ErrorReporter.ShowError(logString + "\n\n" + stackTrace);
            }
            else
            {
                IsActive = true;
            }

            Write("\n" + logString + "\n\n" + stackTrace, true, "red");
        }
        else
        {
            SessionLog.Write(type.ToString().ToUpper(), logString);
        }
    }

    private static string GetGameState()
    {
        string triggers = Triggers.TriggersStack != null ? string.Join(" > ", Triggers.TriggersStack.Select(n => n.TriggerType)) : "None";
        return $"round {Phases.RoundCounter}, subphase {Phases.CurrentSubPhase?.GetType().ToString() ?? "None"} (ID {Phases.CurrentSubPhase?.ID ?? 0}), " +
            $"trigger {Triggers.CurrentTrigger?.Name ?? "None"}, trigger stack {triggers}, " +
            $"ship {Selection.ThisShip?.PilotInfo.PilotName ?? "None"}, another ship {Selection.AnotherShip?.PilotInfo.PilotName ?? "None"}";
    }

    public static bool IsHiddenError(string text)
    {
        if ((text == "ClientDisconnected due to error: Timeout") ||
            (text == "ServerDisconnected due to error: Timeout") ||
            text.StartsWith("Screen position out of view frustum")) return true;

        if (text == "SerializedObject target has been destroyed.") return true;

        if (text == "Material doesn't have a color property '_Color'") return true;

        // Offline client errors, no need to report to user
        if (text.StartsWith("WebRequestException:")) return true;
        if (text.StartsWith("Curl error")) return true;
        if (text.StartsWith("Unable to perform online search:")) return true;

        return false;
    }

    public static void ProcessCommand(string inputText)
    {
        if (string.IsNullOrEmpty(inputText)) return;

        List<string> blocks = inputText.Split(' ').ToList();
        string keyword = blocks.FirstOrDefault();
        blocks.RemoveAt(0);

        Dictionary<string, string> parameters = new Dictionary<string, string>();
        foreach (var item in blocks)
        {
            string[] paramValue = item.Split(':');
            if (paramValue.Length == 2) parameters.Add(paramValue[0], paramValue[1]);
            else if (paramValue.Length == 1) parameters.Add(paramValue[0], null);
        }

        if (AvailableCommands.ContainsKey(keyword))
        {
            AvailableCommands[keyword].Execute(parameters);
        }
        else
        {
            Console.Write("Unknown command, enter \"help\" to see list of commands", color: "red");
        }
    }

    public static void AddAvailableCommand(GenericCommand command)
    {
        AvailableCommands.Add(command.Keyword, command);
    }
    public void Awake()
    {
        if (!isAlreadyInitialized)
        {
            isAlreadyInitialized = true;
            ConsoleWindow = transform.Find("ConsoleWindow").gameObject;
            ConsoleOutput = transform.Find("ConsoleWindow").Find("ScrollRect").Find("Viewport").Find("Output").gameObject;
        }
        else
        {
            Destroy(this.gameObject);
        }
    }

    private void Update()
    {
        ProcessKeys();
    }

    private void ProcessKeys()
    {
        if (Input.GetKey(KeyCode.LeftControl) && Input.GetKeyDown(KeyCode.BackQuote))
        {
            ToggleConsole();
        }

        if (Input.GetKeyDown(KeyCode.Tab))
        {
            if (IsActive) Show();
        }
    }

    public static void ToggleConsole()
    {
        if (Logs == null) InitializeLogs();
        IsActive = !IsActive;
        if (IsActive)
        {
            ConsoleWindow.GetComponentInChildren<InputField>().Select();
        }
    }

    private static void ShowLogEntry(LogEntry logEntry)
    {
        GameObject logEntryPrefab = (GameObject)Resources.Load("Prefabs/UI/LogEntry", typeof(GameObject));
        GameObject newLogEntry = Instantiate(logEntryPrefab, ConsoleOutput.transform);

        newLogEntry.GetComponent<Text>().text = logEntry.Text;

        float prefferedHeight = 0;

        if (logEntry.CalculatedPrefferedHeight == 0)
        {
            newLogEntry.GetComponent<RectTransform>().sizeDelta = new Vector2(
                newLogEntry.GetComponent<RectTransform>().sizeDelta.x,
                0
            );

            prefferedHeight = newLogEntry.GetComponent<Text>().preferredHeight - 16;
            logEntry.CalculatedPrefferedHeight = prefferedHeight;
        }
        else
        {
            prefferedHeight = logEntry.CalculatedPrefferedHeight;
        }

        newLogEntry.GetComponent<RectTransform>().sizeDelta = new Vector2(
            newLogEntry.GetComponent<RectTransform>().sizeDelta.x,
            prefferedHeight * 1.25f
        );

        newLogEntry.transform.localPosition = new Vector3(newLogEntry.transform.localPosition.x, -(LOG_ENTRY_MARGIN + totalLogEntryHeight));
        totalLogEntryHeight += newLogEntry.GetComponent<RectTransform>().sizeDelta.y;

        ConsoleOutput.GetComponent<RectTransform>().sizeDelta = new Vector2(ConsoleOutput.GetComponent<RectTransform>().sizeDelta.x, LOG_ENTRY_MARGIN + totalLogEntryHeight);

        UpdateViewPosition();
    }

    private static void UpdateViewPosition()
    {
        ConsoleWindow.GetComponentInChildren<ScrollRect>().verticalNormalizedPosition = 0f;
    }

    private void Show()
    {
        foreach (Transform oldRecord in ConsoleOutput.transform)
        {
            Destroy(oldRecord.gameObject);
            totalLogEntryHeight = 0;
        }

        foreach (var filteredRecord in Logs)
        {
            ShowLogEntry(filteredRecord);
        }
    }

    public void OnEndEdit(GameObject input)
    {
        InputField inputField = input.GetComponent<InputField>();
        ProcessCommand(inputField.text);
        inputField.text = "";
        inputField.Select();
        inputField.ActivateInputField();
    }
}
