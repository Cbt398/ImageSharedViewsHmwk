using ImageSharedViewHmwk.Data;
using ImageSharedViewsHmwk.Web.Models;
using Microsoft.AspNetCore.Hosting;
using Microsoft.AspNetCore.Mvc;
using Microsoft.Extensions.Hosting;
using System;
using System.Diagnostics;
using static System.Net.Mime.MediaTypeNames;
using static System.Runtime.InteropServices.JavaScript.JSType;

namespace ImageSharedViewsHmwk.Web.Controllers
{
    public class HomeController : Controller
    {
        private IConfiguration _configuration;
        private readonly IWebHostEnvironment _webHostEnvironment;

        public HomeController(IConfiguration configuration, IWebHostEnvironment webHostEnvironment)
        {
            _configuration = configuration;
            _webHostEnvironment = webHostEnvironment;
        }

        public IActionResult Index()
        {
            var repo = new ImageRepository(_configuration.GetConnectionString("ConStr"));
            var vm = new IndexViewModel
            {
                Images = repo.GetAll()
            };
            return View(vm);
        }

        public IActionResult ViewImage(int id)
        {
            var repo = new ImageRepository(_configuration.GetConnectionString("ConStr"));
            var image = repo.GetById(id);

            if (image == null)
            {
                return RedirectToAction("Index");
            }

            var vm = new ImageViewModel
            {
                Image = image
            };

            return View(vm);
        }


        [HttpPost]
        public void AddLike(int id)
        {
            var repo = new ImageRepository(_configuration.GetConnectionString("ConStr"));

            var likedIds = HttpContext.Session.Get<List<int>>("likedids");
            if (likedIds == null)
            {
                likedIds = new List<int>();
            }

            if (!likedIds.Contains(id))
            {
                repo.AddLike(id);
                likedIds.Add(id);
                HttpContext.Session.Set("likedids", likedIds);
            }
        }

        public IActionResult GetLikes(int id)
        {
            var repo = new ImageRepository(_configuration.GetConnectionString("ConStr"));
            return Json(repo.GetLikes(id));
        }

        public IActionResult Upload()
        {
            return View();
        }

        
        public IActionResult GetLikedImageIds()
        {
            var likedIds = HttpContext.Session.Get<List<int>>("likedids");
            if (likedIds == null)
            {
                likedIds = new List<int>();
            }
            return Json(likedIds);
        }

        [HttpPost]
        public IActionResult Upload(string title, IFormFile image)
        {
            var repo = new ImageRepository(_configuration.GetConnectionString("ConStr"));

            var fileName = $"{Guid.NewGuid()}{Path.GetExtension(image.FileName)}";
            string fullPath = Path.Combine(_webHostEnvironment.WebRootPath, "images", fileName);
            using var stream = new FileStream(fullPath, FileMode.CreateNew);
            image.CopyTo(stream);

            repo.Add(new ImageSharedViewHmwk.Data.Image
            {
                Title = title,
                ImagePath = fileName,
                UploadedDate = DateTime.Now
            });

            return RedirectToAction("Index");

        }
    }
}
