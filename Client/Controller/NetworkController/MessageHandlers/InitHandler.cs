using System.Text.Json;
using ConsoleApp1.NetworkController;
using ConsoleApp1.Shared.Logger;
using ConsoleApp1.Shared.ShallowModel;

namespace ConsoleApp1.Client.Controller.NetworkController.MessageHandlers;

public class InitHandler : IMessageHandler
{
    private Shared.ShallowModel.GameState _state;
    private Render _render;
    private ShallowMap _receivedMap;

    public InitHandler(Shared.ShallowModel.GameState state, string serialisedObject, Render render)
    {
        if (serialisedObject == null) throw new Exception("serialisedObject is null");
        _receivedMap = JsonSerializer.Deserialize<ShallowMap>(serialisedObject)!;
        _state = state;
        _render = render;
        ISavingLogsStrategy savingLogsStrategy = new SavingLogs(Path.Combine(AppDomain.CurrentDomain.BaseDirectory, "Logs"), $"Client {_receivedMap.PlayerId}");
        var logger = EventLog.GetEventLog();
        logger.Initialise(savingLogsStrategy);
    }
    
    public void Handle()
    {
        _state.Map = _receivedMap;
        _render.RenderAll();
         var logger = EventLog.GetEventLog();
         logger.Log("Game initialised");
        // _render.RenderDeltas();
        
    }
}