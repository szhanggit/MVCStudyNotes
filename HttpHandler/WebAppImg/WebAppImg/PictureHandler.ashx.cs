using System;
using System.Collections.Generic;
using System.Drawing;
using System.Drawing.Imaging;
using System.IO;
using System.Linq;
using System.Web;

namespace WebAppImg
{
    /// <summary>
    /// PictureHandler 的摘要说明
    /// </summary>
    public class PictureHandler : IHttpHandler
    {

        public void ProcessRequest(HttpContext context)
        {
            //int width = 200;
            //int height = 200;
            //Bitmap bitmap = new Bitmap(width, height);
            //Graphics g = Graphics.FromImage((Image)bitmap);
            //g.FillRectangle(Brushes.Red, 0f, 0f, bitmap.Width, bitmap.Height);  // fill the entire bitmap with a red rectangle  
            //MemoryStream mem = new MemoryStream();
            //bitmap.Save(mem, ImageFormat.Png);
            //byte[] buffer = mem.ToArray();
            //context.Response.ContentType = "image/png";
            //context.Response.BinaryWrite(buffer);
            //context.Response.Flush();

            //Get Height and width from Query string  
            int Width = Int32.Parse(context.Request.QueryString["width"]);
            int Height = Int32.Parse(context.Request.QueryString["height"]);
            //Get Picture from Server  
            string abc = context.Server.MapPath("~/Pic1.jpg");
            Image img = Image.FromFile(context.Server.MapPath("~/Pic1.jpg"));
            Image _img = new Bitmap(Height, Width);
            Graphics graphics = Graphics.FromImage(_img);
            //Resize picture according to size  
            graphics.DrawImage(img, 0, 0, Width, Height);
            graphics.CompositingQuality = System.Drawing.Drawing2D.CompositingQuality.HighSpeed;
            graphics.Dispose();
            img.Dispose();
            //Create outpur sream  
            MemoryStream str = new MemoryStream();
            _img = _img.GetThumbnailImage(Width, Height, null, IntPtr.Zero);
            _img.Save(str, System.Drawing.Imaging.ImageFormat.Png);
            _img.Dispose();
            str.WriteTo(context.Response.OutputStream);
            str.Dispose();
            str.Close();
            //Set response type  
            context.Response.ContentType = ".jpg";
            context.Response.End();
        }

        public bool IsReusable
        {
            get
            {
                return false;
            }
        }
    }
}