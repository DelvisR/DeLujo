using Microsoft.AspNet.SignalR;
using Microsoft.AspNet.SignalR.Hubs;

namespace CajaComun
{
    [HubName("notificationHub")]   //this is for use a name to use in the client
    public class NotificationHub : Hub
    {
        [HubMethodName("enviarAlerta")]
        public void EnviarAlerta(string valor) //Método que se puede llamar desde el cliente para enviarle una alerta a todos los clientes
        {
            Clients.All.showAlert(valor);
        }
    }
}