using System;
using System.Collections.Generic;
using System.Linq;
using System.Threading.Tasks;
using SkiaSharp;
using System.IO;


namespace Myrsik.Common
{
    public static class ImageHelper
    {
        private const int MaxPreviewHeight = 300;
        private const int MaxPreviewWidth = 300;

        private const int MaxImageHeight = 1024;
        private const int MaxImageWidth = 1024;

        private const int MaxShareHeight = 315;
        private const int MaxShareWidth = 600;

        private const int Quality = 80;

        public static void SaveImage(Stream stream, string rootPath, string filename)
        {
            using (var inputStream = new SKManagedStream(stream))
            {
                using (var original = SKBitmap.Decode(inputStream))
                {
                    int width, height;
                    if (original.Width > original.Height)
                    {
                        width = MaxImageWidth;
                        height = original.Height * MaxImageHeight / original.Width;
                    }
                    else
                    {
                        width = original.Width * MaxImageWidth / original.Height;
                        height = MaxImageHeight;
                    }

                    using (var resized = original.Resize(new SKImageInfo(width, height), SKBitmapResizeMethod.Lanczos3))
                    {
                        if (resized == null)
                            throw new Exception("Can't resize image");

                        using (var image = SKImage.FromBitmap(resized))
                        {
                            using (var output = File.OpenWrite(Path.Combine(rootPath, filename) + ".jpeg"))
                            {
                                image.Encode(SKEncodedImageFormat.Jpeg, Quality).SaveTo(output);
                            }
                        }
                    }
                }
            }
        }

        public static void SaveImageWithPreview(Stream stream, string rootPath, string filename)
        {
            using (var inputStream = new SKManagedStream(stream))
            {
                using (var original = SKBitmap.Decode(inputStream))
                {
                    int width, height;
                    if (original.Width > original.Height)
                    {
                        width = MaxImageWidth;
                        height = original.Height * MaxImageHeight / original.Width;
                    }
                    else
                    {
                        width = original.Width * MaxImageWidth / original.Height;
                        height = MaxImageHeight;
                    }

                    using (var resized = original.Resize(new SKImageInfo(width, height), SKBitmapResizeMethod.Lanczos3))
                    {
                        if (resized == null)
                            throw new Exception("Can't resize image");

                        using (var image = SKImage.FromBitmap(resized))
                        {
                            using (var output = File.OpenWrite(Path.Combine(rootPath, "large", filename) + ".jpeg"))
                            {
                                image.Encode(SKEncodedImageFormat.Jpeg, Quality).SaveTo(output);
                            }
                        }
                    }


                    
                    if (original.Width > original.Height)
                    {
                        width = MaxPreviewWidth;
                        height = original.Height * MaxPreviewHeight / original.Width;
                    }
                    else
                    {
                        width = original.Width * MaxPreviewWidth / original.Height;
                        height = MaxPreviewHeight;
                    }

                    using (var resized = original.Resize(new SKImageInfo(width, height), SKBitmapResizeMethod.Lanczos3))
                    {
                        if (resized == null)
                            throw new Exception("Can't resize image");

                        using (var image = SKImage.FromBitmap(resized))
                        {
                            using (var output = File.OpenWrite(Path.Combine(rootPath, "preview", filename) + ".jpeg"))
                            {
                                image.Encode(SKEncodedImageFormat.Jpeg, Quality).SaveTo(output);
                            }
                        }
                    }

                }
            }
        }

        public static void CreateShareImage(Stream stream, string rootPath, string filename)
        {
            stream.Seek(0, SeekOrigin.Begin);
            using (var inputStream = new SKManagedStream(stream))
            {
                using (var original = SKBitmap.Decode(inputStream))
                {
                    SKImageInfo info = new SKImageInfo(MaxShareWidth, MaxShareHeight);
                    SKSurface surface = SKSurface.Create(info);
                    SKCanvas canvas = surface.Canvas;
                    canvas.Clear(SKColors.White);

                    // create a paint object so that drawing can happen at a higher resolution
                    SKPaint paint = new SKPaint
                    {
                        IsAntialias = true,
                        FilterQuality = SKFilterQuality.High
                    };


                    int width, height;
                    SKRectI outRect;
                    if (original.Width / MaxShareWidth > original.Height / MaxShareHeight)
                    {
                        width = MaxShareWidth;
                        height = original.Height * MaxShareWidth / original.Width;

                        outRect = new SKRectI(0, (MaxShareHeight - height) / 2, MaxShareWidth, (MaxShareHeight + height) / 2);
                    }
                    else
                    {
                        width = original.Width * MaxShareHeight / original.Height;
                        height = MaxShareHeight;
                        outRect = new SKRectI((MaxShareWidth - width) / 2, 0, (MaxShareWidth + width) / 2, MaxShareHeight);
                    }

                    using (var resized = original.Resize(new SKImageInfo(width, height), SKBitmapResizeMethod.Lanczos3))
                    {
                        if (resized == null)
                            throw new Exception("Can't resize image");

                        // draw the source bitmap over the white
                        canvas.DrawBitmap(resized, outRect, paint);
                    }
                    
                    // create an image for saving/drawing
                    canvas.Flush();

                    using (var image = surface.Snapshot())
                    {
                        using (var output = File.OpenWrite(Path.Combine(rootPath, "share", filename) + ".jpeg"))
                        {
                            image.Encode(SKEncodedImageFormat.Jpeg, Quality).SaveTo(output);
                        }
                    }
                }
            }
        }

    }
}
