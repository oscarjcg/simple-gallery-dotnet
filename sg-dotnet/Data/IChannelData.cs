using System;
using sg_dotnet.Models;

namespace sg_dotnet.Data
{
    public interface IChannelData
    {
        Channel Add(Channel newChannel);
        Channel Update(Channel updatedChannel);
        Channel Delete(int id);
        IEnumerable<Channel> GetAll();
        Channel GetbyId(int id);
        Channel GetbyName(string name);
        IEnumerable<Channel> Search(string name);
    }
}

