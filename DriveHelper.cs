using System;
using System.IO;
using System.Text;

namespace OSFileManager
{
    public static class DriveHelper
    {
        // Text report for every drive on the computer
        public static string GetDriveInfoText()
        {
            var sb = new StringBuilder();

            foreach (DriveInfo d in DriveInfo.GetDrives())
            {
                sb.AppendLine($"Drive {d.Name}  ({d.DriveType})");

                try
                {
                    if (d.IsReady)
                    {
                        string label = string.IsNullOrEmpty(d.VolumeLabel) ? "-" : d.VolumeLabel;
                        long used = d.TotalSize - d.TotalFreeSpace;
                        int usedPercent = d.TotalSize == 0 ? 0 : (int)(used * 100 / d.TotalSize);

                        sb.AppendLine($"   Label       : {label}");
                        sb.AppendLine($"   File system : {d.DriveFormat}");
                        sb.AppendLine($"   Total size  : {FormatSize(d.TotalSize)}");
                        sb.AppendLine($"   Used        : {FormatSize(used)} ({usedPercent}%)");
                        sb.AppendLine($"   Free        : {FormatSize(d.AvailableFreeSpace)}");
                    }
                    else
                    {
                        sb.AppendLine("   Not ready");
                    }
                }
                catch (IOException)
                {
                    sb.AppendLine("   Cannot read this drive");
                }
                catch (UnauthorizedAccessException)
                {
                    sb.AppendLine("   Access denied");
                }

                sb.AppendLine();
            }

            return sb.ToString();
        }

        public static string FormatSize(long bytes)
        {
            string[] units = { "B", "KB", "MB", "GB", "TB" };
            double size = bytes;
            int i = 0;

            while (size >= 1024 && i < units.Length - 1)
            {
                size /= 1024;
                i++;
            }

            return $"{size:0.##} {units[i]}";
        }
    }
}
