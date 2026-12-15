using System;
using System.Drawing;
using System.IO;
using System.Net;
using System.Threading;
using System.Windows.Forms;

namespace SerialTVCatalog
{
    /// <summary>Downloads explicitly configured poster image URLs; no catalogue API is used.</summary>
    internal static class StaticPosterLoader
    {
        private static readonly SemaphoreSlim Gate = new SemaphoreSlim(4);

        public static void Load(string url, PictureBox target)
        {
            if (String.IsNullOrWhiteSpace(url) || target == null) return;
            SynchronizationContext uiContext = SynchronizationContext.Current;
            ThreadPool.QueueUserWorkItem(state =>
            {
                Bitmap image = null;
                try
                {
                    Gate.Wait();
                    try
                    {
                        using (var client = new WebClient())
                        using (var stream = new MemoryStream(client.DownloadData(url)))
                        using (var decoded = Image.FromStream(stream))
                            image = new Bitmap(decoded);
                    }
                    finally { Gate.Release(); }
                    if (image == null || target.IsDisposed || uiContext == null) { if (image != null) image.Dispose(); return; }
                    uiContext.Post(callbackState =>
                    {
                        if (target.IsDisposed) image.Dispose();
                        else { target.Image = image; target.SizeMode = PictureBoxSizeMode.Zoom; }
                    }, null);
                }
                catch { if (image != null) image.Dispose(); }
            });
        }
    }
}
