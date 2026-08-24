using System.Globalization;

namespace ConsoleApp1.Shared.Logger;

public class EventLog
{
    private EventLog(){}
    private static EventLog? _eventLog;
    private ISavingLogsStrategy? SavingLogsStrategy { get; set; }
    
    public static EventLog GetEventLog()
    {
        if (_eventLog == null)
            _eventLog = new EventLog();
        return _eventLog;
    }

    public void Initialise(ISavingLogsStrategy savingLogsStrategy)
    {
        SavingLogsStrategy = savingLogsStrategy;
    }
    
    public List<string> GetAllLogs()
    {
        if (SavingLogsStrategy == null)
            return new List<string>{"Saving Logs Strategy not intialised"};
        return SavingLogsStrategy.Load().Reverse().ToList();
    }
    
    //with logType argument saves a specified log and prints logs
    //with no arguments only print logs
    public void Log(string context)
    {
        if (SavingLogsStrategy == null) return;
        string message = context;
        SavingLogsStrategy.Save($"{DateTime.Now.ToString(CultureInfo.CurrentCulture)} : {message}");
     }
    
    public string GetSavePath()
    {
        if (SavingLogsStrategy == null) 
            throw new NullReferenceException("Saving Logs Strategy not intialised");
        return SavingLogsStrategy.SavePath;
    }
}