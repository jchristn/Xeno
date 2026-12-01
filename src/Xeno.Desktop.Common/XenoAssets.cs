namespace Xeno.Desktop.Common
{
    using System;
    using System.IO;
    using Avalonia.Controls;
    using Avalonia.Media.Imaging;

    /// <summary>
    /// Embedded Xeno artwork for windows, the tray icon, and the Dock.
    /// </summary>
    public static class XenoAssets
    {
        /// <summary>
        /// Open the Xeno logo PNG.
        /// </summary>
        /// <returns>Stream, or null when missing. The caller disposes it.</returns>
        public static Stream? OpenLogoPng()
        {
            return typeof(XenoAssets).Assembly.GetManifestResourceStream("Xeno.Desktop.Common.logo.png");
        }

        /// <summary>
        /// Load the Xeno logo as a bitmap.
        /// </summary>
        /// <returns>Bitmap, or null when missing.</returns>
        public static Bitmap? LoadLogo()
        {
            using (Stream? stream = OpenLogoPng())
            {
                return stream == null ? null : new Bitmap(stream);
            }
        }

        /// <summary>
        /// Open the monochrome macOS menu bar icon PNG: a black silhouette of the logo on a transparent background. macOS
        /// treats it as a template image and draws it dark on a light menu bar and light on a dark one.
        /// </summary>
        /// <returns>Stream, or null when missing. The caller disposes it.</returns>
        public static Stream? OpenMacTrayIconPng()
        {
            return typeof(XenoAssets).Assembly.GetManifestResourceStream("Xeno.Desktop.Common.tray-macos.png");
        }

        /// <summary>
        /// Load the tray icon for this OS: the monochrome template silhouette on macOS, the full-color logo elsewhere.
        /// </summary>
        /// <returns>Icon, or null when missing.</returns>
        public static WindowIcon? LoadTrayIcon()
        {
            if (!OperatingSystem.IsMacOS()) return LoadWindowIcon();
            using (Stream? stream = OpenMacTrayIconPng())
            {
                return stream == null ? LoadWindowIcon() : new WindowIcon(stream);
            }
        }

        /// <summary>
        /// Load the Xeno window icon.
        /// </summary>
        /// <returns>Icon, or null when missing.</returns>
        public static WindowIcon? LoadWindowIcon()
        {
            using (Stream? stream = OpenLogoPng())
            {
                return stream == null ? null : new WindowIcon(stream);
            }
        }
    }
}
