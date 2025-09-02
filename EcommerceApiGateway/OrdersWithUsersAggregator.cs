using EcommerceApiGateway.Dtos;
using Newtonsoft.Json;
using Ocelot.Middleware;
using Ocelot.Multiplexer;
using System.Net;
using System.Text;

namespace EcommerceApiGateway
{
    //public class OrdersWithUsersAggregator : IDefinedAggregator
    //{
    //    public async Task<DownstreamResponse> Aggregate(List<HttpContext> responses)
    //    {
    //        var ordersResponse = await responses[0].Items.DownstreamResponse().Content.ReadAsStringAsync();
    //        var usersResponse = await responses[1].Items.DownstreamResponse().Content.ReadAsStringAsync();

    //        var orders = JsonConvert.DeserializeObject<List<OrderDto>>(ordersResponse);
    //        var users = JsonConvert.DeserializeObject<UserDto>(usersResponse);

           
    //        foreach (var order in orders)
    //        {
    //            if (order.UserId == users.Id)
    //            {
    //                order.UserName = users.Name;
    //                order.UserEmail = users.Email;
    //            }
    //        }

    //        var stringContent = new StringContent(JsonConvert.SerializeObject(orders), Encoding.UTF8, "application/json");
    //        return new DownstreamResponse(stringContent, HttpStatusCode.OK, new List<Header>(), "application/json");
    //    }
    //}

}
