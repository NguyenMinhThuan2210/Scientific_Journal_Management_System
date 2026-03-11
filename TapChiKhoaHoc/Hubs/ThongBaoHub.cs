using Microsoft.AspNetCore.SignalR;
using System.Threading.Tasks;
namespace TapChiKhoaHoc.Hubs
{
    public class ThongBaoHub:Hub
    {
        public async Task JoinGroup(string userId)
        {
            await Groups.AddToGroupAsync(Context.ConnectionId, "User_" + userId);
        }
    }
}
