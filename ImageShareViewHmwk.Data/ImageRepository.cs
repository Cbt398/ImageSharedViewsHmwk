using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using static System.Net.Mime.MediaTypeNames;

namespace ImageSharedViewHmwk.Data
{
    public class ImageRepository
    {
        private readonly string _connectionString;

        public ImageRepository(string connectionString)
        {
            _connectionString = connectionString;
        }

        public List<Image> GetAll()
        {
            using var ctx = new ImageDataContext(_connectionString);
            return ctx.images.OrderByDescending(i => i.UploadedDate).ToList();
        }

        public void Add(Image image)
        {
            using var ctx = new ImageDataContext(_connectionString);
            image.UploadedDate = DateTime.Now;
            image.Likes = 0;
            ctx.images.Add(image);
            ctx.SaveChanges();
        }

        public Image GetById(int id)
        {
            using var ctx = new ImageDataContext(_connectionString);
            return ctx.images.FirstOrDefault(p => p.Id == id);
        }

        public int GetLikes(int id)
        {
            using var ctx = new ImageDataContext(_connectionString);
            if (GetById(id) != null)
            {
                return ctx.images.FirstOrDefault(p => p.Id == id).Likes;
            }
            else
            {
                return 0;
            }
        }

        public void AddLike(int id)
        {
            using var ctx = new ImageDataContext(_connectionString);
            Image image = ctx.images.FirstOrDefault(i => i.Id == id);
            if (image != null)
            {
                image.Likes++;
                ctx.SaveChanges();

            }
        }
    }
}
