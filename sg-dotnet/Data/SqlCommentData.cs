using System;
using Microsoft.EntityFrameworkCore;
using sg_dotnet.Models;

namespace sg_dotnet.Data
{
    public partial class GalleryDbContext
    {
        public class SqlCommentData : ICommentData
        {
            private readonly GalleryDbContext db;

            public SqlCommentData(GalleryDbContext db)
            {
                this.db = db;
            }

            public Comment Add(Comment newComment)
            {
                db.comments.Add(newComment);
                db.SaveChanges();
                return newComment;
            }

            public int DeleteChannelComments(int id)
            {
                // Single DELETE statement instead of loading and removing each comment.
                return db.comments
                    .Where(c => c.ChannelId == id)
                    .ExecuteDelete();
            }

            Comment ICommentData.Delete(int id)
            {
                var comment = db.comments.Find(id);
                if (comment == null) return null;
                db.comments.Remove(comment);
                db.SaveChanges();
                return comment;
            }

            IEnumerable<Comment> ICommentData.GetAll()
            {
                return db.comments;
            }

            public IEnumerable<Comment> GetChannelComments(int id)
            {
                var query = from r in db.comments
                            where r.ChannelId == id
                            select r;
                return query;
            }
        }
    }
}

