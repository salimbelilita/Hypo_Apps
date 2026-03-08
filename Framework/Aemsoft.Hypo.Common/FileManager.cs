using System;
using System.IO;
using System.Reflection;
using System.Drawing;
using System.Runtime.InteropServices;
using System.Threading;
using System.Diagnostics;

namespace Aemsoft.Hypo.Common
{
	public class FileManger
	{
		[StructLayout(LayoutKind.Sequential)]
		private struct SHFILEINFO
		{
			public IntPtr hIcon;
			public IntPtr iIcon;
			public uint dwAttributes;
			[MarshalAs(UnmanagedType.ByValTStr, SizeConst = 260)]
			public string szDisplayName;
			[MarshalAs(UnmanagedType.ByValTStr, SizeConst = 80)]
			public string szTypeName;
		};

		private const uint SHGFI_ICON = 0x100;
		private const uint SHGFI_LARGEICON = 0x0;
		private const uint SHGFI_SMALLICON = 0x1;

		private const int THREAD_EXISTS_TIMEOUT = 1000;
		private static bool _exists;
		private static string _path;

		[DllImport("shell32.dll")]
		private static extern IntPtr SHGetFileInfo(
			string pszPath,
			uint dwFileAttributes,
			ref SHFILEINFO psfi,
			uint cbSizeFileInfo,
			uint uFlags);

		public static Icon GetSmallIcon(string filename) 
		{
			if (!File.Exists(filename)) 
				return (Icon) null;

			SHFILEINFO shinfo = new SHFILEINFO();

			IntPtr hImg = SHGetFileInfo(
				filename,
				0,
				ref shinfo,
				(uint) Marshal.SizeOf(shinfo),
				SHGFI_ICON | SHGFI_SMALLICON);

			return Icon.FromHandle(shinfo.hIcon);
		}
		
		public static Icon GetLargeIcon(string filename) 
		{
			if (!File.Exists(filename)) 
				return (Icon) null;

			SHFILEINFO shinfo = new SHFILEINFO();

			IntPtr hImg = SHGetFileInfo(
				filename,
				0,
				ref shinfo,
				(uint) Marshal.SizeOf(shinfo),
				SHGFI_ICON | SHGFI_LARGEICON);

			return Icon.FromHandle(shinfo.hIcon);
		}

		public static string GetTempFileName(string extension)
		{
            return Path.Combine(GetTempPath() , Guid.NewGuid().ToString() + "." + extension);
		}

		public static string GetTempPath()
		{
			string tempPath = Path.Combine(Path.GetTempPath(), Assembly.GetEntryAssembly().GetName().Name);
			if (!Directory.Exists(tempPath))
			{
				Directory.CreateDirectory(tempPath);
			}
		 	return  tempPath;
		}

		public static void CleanUpTemp()
		{
			string tempPath = GetTempPath();
			if (Directory.Exists(tempPath))
			{
				string[] fileNames = Directory.GetFiles(tempPath);
				foreach (string fileName in fileNames)
				{
					SafeDeleteFileWithoutException(fileName, true);
				}
			}
		}
        public static bool SafeDeleteFileWithoutException(string fileName, bool forceDelete)
		{
			try
			{
				SafeDeleteFile(fileName,forceDelete);
                return true;
			} //We catch all the possible exceptions for the delete.
			catch(UnauthorizedAccessException)
			{
			}
			catch(ArgumentException)
			{
			}					
			catch(PathTooLongException)
			{
			}
			catch(DirectoryNotFoundException)
			{
			}
			catch(IOException)
			{
			}
			catch(NotSupportedException)
			{
			}
            return false;
		}
		public static void SafeDeleteFile(string fileName)
		{
			SafeDeleteFile(fileName, false);
		}
		public static void SafeDeleteFile(string fileName, bool forceDelete)
		{
			if (System.IO.File.Exists(fileName))
			{
				if (forceDelete)
				{
					System.IO.File.SetAttributes(fileName,FileAttributes.Normal);
				}
				System.IO.File.Delete(fileName);
			}
		}

		public static void SetFileWritable(string fileName)
		{
			FileAttributes fa = File.GetAttributes(fileName);
			File.SetAttributes( fileName, fa & ~FileAttributes.ReadOnly );
		}

        public static void SetFileReadOnly( string fileName )
        {
            FileAttributes fa = File.GetAttributes( fileName );
            File.SetAttributes( fileName, fa | FileAttributes.ReadOnly );
        }
		public static string ExpandPathOrFileName(string pathOrFileName)
		{
			string newPath = pathOrFileName.ToUpper();
			newPath = newPath.Replace("%APPLICATIONDATA%", System.Environment.GetFolderPath(System.Environment.SpecialFolder.ApplicationData));

			return newPath;
		}

		public static void EnsurePathExists(string path)
		{
            System.IO.DirectoryInfo di = new System.IO.DirectoryInfo(path);
			if (!di.Exists)
			{
				di.Create();
			}
		}
		public static bool FastDirectoryExists(string path)
		{
			_exists = false;
			_path = path;

			Thread thread = new Thread( new ThreadStart(DirectoryExistsThreadDelegate) );			
			thread.Start();
			thread.Join(THREAD_EXISTS_TIMEOUT);
			thread.Interrupt();

			return _exists;
		}
		public static bool FastFileExists(string path)
		{
			_exists = false;
			_path = path;

			Thread thread = new Thread( new ThreadStart(FileExistsThreadDelegate) );			
			thread.Start();
			thread.Join(THREAD_EXISTS_TIMEOUT);
			thread.Interrupt();

			return _exists;
		}

		private static void FileExistsThreadDelegate()
		{			
			_exists = File.Exists(_path);
		}

		private static void DirectoryExistsThreadDelegate()
		{	
			_exists = Directory.Exists(_path);
		}
		public static string GetFileContent( string fileName )
		{
			string result = "";

			if ( File.Exists( fileName ) )
			{
				StreamReader reader = File.OpenText( fileName );
				result = reader.ReadToEnd();
				reader.Close();
			}

			return result;
		}

		public static void SaveFileContent( string fileName, string content )
		{
			if ( File.Exists( fileName ) )
			{
				File.Delete( fileName );
			}
			StreamWriter writer = File.CreateText( fileName );
			writer.Write( content );
			writer.Close();
		}


        public static string GetFullPath( string absoluteOrRelativePath )
        {
            if (Path.IsPathRooted( absoluteOrRelativePath ))
            {
                return absoluteOrRelativePath;
            }
            else //Path Relatif
            {
                string assemblyFilePath = typeof( FileManger ).Assembly.CodeBase;
                Uri assemblyUri = new Uri( assemblyFilePath );
                string directoryName = Path.GetDirectoryName( assemblyUri.LocalPath );
                return Path.Combine( directoryName, absoluteOrRelativePath );
            }
        }
		public static string GetFilePathFromCurrentFolder(string fileName) 
		{
			string assemblyFilePath = typeof(FileManger).Assembly.CodeBase;
			int startIndex = 8;
			string path = assemblyFilePath.Substring(startIndex, assemblyFilePath.LastIndexOf(@"/") - startIndex);
			return Path.Combine( path, fileName );
		}


        public static void OpenFileWithDefaultApplication( string fileName )
        {
            Process process = new Process( );
            process.StartInfo.FileName = fileName;
            process.StartInfo.Verb = "Open";
            process.StartInfo.WindowStyle = System.Diagnostics.ProcessWindowStyle.Normal;
            process.Start( );
        }
        
        public static void AppendToTextFile( string filePath, string textToAdd )
        {
            using ( FileStream fs = new FileStream( filePath, FileMode.Append , FileAccess.Write ) )
            {
                using ( StreamWriter sw = new StreamWriter( fs, System.Text.Encoding.Default ) )
                {
                    sw.WriteLine( textToAdd );
                    sw.Flush( );
                    sw.Close( );
                    fs.Close( );
                }
            }
        }


	}
}
