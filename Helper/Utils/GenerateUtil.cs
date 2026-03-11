using System;
using System.Collections.Generic;
using System.IO;
using System.Linq;
using System.Security.AccessControl;
using System.Security.Principal;
using System.Text;
using System.Web;

namespace BatDongSan.Helper.Utils
{
    public static class GenerateUtil
    {
        public static RouteData GetRouteData()
        {
            var routeValues = HttpContext.Current.Request.RequestContext.RouteData.Values;
            RouteData routData = new RouteData();
            if (routeValues.ContainsKey("controller"))
                routData.Controller = (string)routeValues["controller"];
            else
                routData.Controller = string.Empty;

            if (routeValues.ContainsKey("action"))
                routData.Action = (string)routeValues["action"];
            else
                routData.Action = string.Empty;

            return routData;
        }
        public class RouteData
        {
            public string Controller;
            public string Action;
            public string Areas;
        }
        //Set Full quyền cho mội user truy cập 1 folder
        public static bool SetFullControlPermissions(string path)
        {
            const FileSystemRights rights = FileSystemRights.FullControl;

            var allUsers = new SecurityIdentifier(WellKnownSidType.BuiltinUsersSid, null);

            // Add Access Rule to the actual directory itself
            var accessRule = new FileSystemAccessRule(
                allUsers,
                rights,
                InheritanceFlags.None,
                PropagationFlags.NoPropagateInherit,
                AccessControlType.Allow);

            var info = new DirectoryInfo(path);
            var security = info.GetAccessControl(AccessControlSections.Access);

            bool result;
            security.ModifyAccessRule(AccessControlModification.Set, accessRule, out result);

            if (!result)
            {
                //throw new InvalidOperationException("Failed to give full-control permission to all users for path " + path);
                return false;
            }

            // add inheritance
            var inheritedAccessRule = new FileSystemAccessRule(
                allUsers,
                rights,
                InheritanceFlags.ContainerInherit | InheritanceFlags.ObjectInherit,
                PropagationFlags.InheritOnly,
                AccessControlType.Allow);

            bool inheritedResult;
            security.ModifyAccessRule(AccessControlModification.Add, inheritedAccessRule, out inheritedResult);

            if (!inheritedResult)
            {
                //throw new InvalidOperationException("Failed to give full-control permission inheritance to all users for " + path);
                return false;
            }

            info.SetAccessControl(security);
            return true;
        }
        // Convert a Word 2008 .docx to Word 2003 .doc
        public static void AsposeConvertTo(string input, string output)
        {
            try
            {
                Aspose.Words.Document doc = new Aspose.Words.Document(input);
               
                doc.Save(output);
            }
            catch (Exception ex)
            {
                
            }
        }

        // Convert a Word 2008 .docx to Word 2003 .doc
        public static void AsposeCreateDOC(string ouput)
        {
            try
            {
                Aspose.Words.Document doc = new Aspose.Words.Document();
                Aspose.Words.DocumentBuilder builder = new Aspose.Words.DocumentBuilder(doc);
                doc.Save(ouput);
            }
            catch (Exception ex)
            {
                
            }
        }
        public static void CopyFile(string source, string destination)
        {
            FileInfo sourceFile = new FileInfo(source);
            FileInfo destFile = new FileInfo(destination);

            CopyFile(sourceFile, destFile);
        }

        public static void CopyFile(FileInfo source,
                                    FileInfo destination)
        {
            CopyFile(source, destination, true, true);
        }

        public static void CopyFile(FileInfo source,
                                    FileInfo destination,
                                    bool preserveFileDate,
                                    bool overwriteIfExists)
        {

            //check source exists
            if (!source.Exists)
            {
                string message = "File '" + source.FullName + "' does not exist";
                throw new FileNotFoundException(message);
            }

            //does destinations directory exist ?
            if (destination.Directory != null && !destination.Directory.Exists)
            {
                destination.Directory.Create();
            }

            //make sure we can write to destination
            if (destination.Exists && (destination.Attributes & FileAttributes.ReadOnly) == FileAttributes.ReadOnly)
            {
                String message = "Unable to open file '" + destination.FullName + "' for writing.";
                throw new IOException(message);
            }

            //makes sure it is not the same file        
            if (source.DirectoryName.Equals(destination.DirectoryName))
            {
                String message = "Unable to write file '" + source + "' on itself.";
                throw new IOException(message);
            }


            File.Copy(source.FullName, destination.FullName, overwriteIfExists);
            destination.Refresh();

            if (source.Length != destination.Length)
            {
                String message =
                  "Failed to copy full contents from "
                  + source.FullName
                  + " to "
                  + destination.FullName;
                throw new IOException(message);
            }

            if (preserveFileDate)
            {
                //file copy should preserve file date
                destination.LastWriteTime = source.LastWriteTime;
            }
        }
        public static string CheckLetter(string tienToPhieu, string lastID)
        {
            StringBuilder sb = new StringBuilder();
            var date = DateTime.Now;
            string nam = date.Year.ToString();
            nam = nam.Remove(0, 2);
            string thang = string.Empty,
                ngay = string.Empty;
            if (date.Month < 10)
            {
                thang = "0" + date.Month;
            }
            else
            {
                thang = date.Month.ToString();
            }

            if (date.Day < 10)
            {
                ngay = "0" + date.Day;
            }
            else
            {
                ngay = date.Day.ToString();
            }

            string dateOfID = nam + thang + ngay;

            bool inDay = (lastID ?? string.Empty).Contains(dateOfID);
            if (inDay == false)
            {
                return tienToPhieu + nam + thang + ngay + "-001";
            }
            else
            {
                int? idSuffix = Convert.ToInt32(lastID.Substring(lastID.Length - 3)) + 1;
                if (idSuffix <= 0 || idSuffix == null)
                    return tienToPhieu + nam + thang + ngay + "-001";
                else
                {
                    sb.Append(idSuffix.ToString());
                    while (sb.Length < 3)
                    {
                        sb.Insert(0, "0");
                    }
                    return tienToPhieu + nam + thang + ngay + "-" + sb.ToString();
                }
            }
        }
        public static string CheckLetterPA(string tienToPhieu, string lastID)
        {
            StringBuilder sb = new StringBuilder();
            var date = DateTime.Now;
            string nam = date.Year.ToString();
            nam = nam.Remove(0, 2);
            string thang = string.Empty,
                ngay = string.Empty;
            if (date.Month < 10)
            {
                thang = "0" + date.Month;
            }
            else
            {
                thang = date.Month.ToString();
            }

            if (date.Day < 10)
            {
                ngay = "0" + date.Day;
            }
            else
            {
                ngay = date.Day.ToString();
            }

            string dateOfID = nam + thang + ngay;

            bool inDay = (lastID ?? string.Empty).Contains(dateOfID);
            if (inDay == false)
            {
                return tienToPhieu + nam + thang + ngay + "-0001";
            }
            else
            {
                int? idSuffix = Convert.ToInt32(lastID.Substring(lastID.Length - 4)) + 1;
                if (idSuffix <= 0 || idSuffix == null)
                    return tienToPhieu + nam + thang + ngay + "-0001";
                else
                {
                    sb.Append(idSuffix.ToString());
                    while (sb.Length < 4)
                    {
                        sb.Insert(0, "0");
                    }
                    return tienToPhieu + nam + thang + ngay + "-" + sb.ToString();
                }
            }
        }
    }
}