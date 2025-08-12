var builder = WebApplication.CreateBuilder(args);
builder.Services.AddSignalR();
var app = builder.Build();

app.MapGet("/", () => Results.Text(@"<!doctype html><html><body>
<h3>SignalR Chat</h3>
<input id='u' placeholder='User'/><input id='m' placeholder='Message'/>
<button onclick='send()'>Send</button>
<ul id='log'></ul>
<script src='https://cdnjs.cloudflare.com/ajax/libs/microsoft-signalr/8.0.7/signalr.min.js'></script>
<script>
const c = new signalR.HubConnectionBuilder().withUrl('/hub').build();
c.on('ReceiveMessage', (u,m)=>{ const li=document.createElement('li'); li.textContent = u+': '+m; document.getElementById('log').appendChild(li); });
c.start();
function send(){ c.invoke('SendMessage', document.getElementById('u').value, document.getElementById('m').value); }
</script>
</body></html>", "text/html"));
app.MapHub<ChatHub>("/hub");
app.Run();
