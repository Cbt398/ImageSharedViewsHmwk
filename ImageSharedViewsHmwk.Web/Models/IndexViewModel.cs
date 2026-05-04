using ImageSharedViewHmwk.Data;
using System;
using System.Diagnostics.Contracts;

namespace ImageSharedViewsHmwk.Web.Models
{
    
        public class IndexViewModel
        {
            public List<Image> Images { get; set; }
    }
    public class ImageViewModel
    {
        public Image Image { get; set; }
    }


}
