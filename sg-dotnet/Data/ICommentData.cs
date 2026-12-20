using System;
using sg_dotnet.Models;

namespace sg_dotnet.Data
{
    public interface ICommentData
    {
        Comment Add(Comment newComment);
        Comment Delete(int id);
        IEnumerable<Comment> GetAll();
        int DeleteChannelComments(int id);
        IEnumerable<Comment> GetChannelComments(int id);
    }
}
 
