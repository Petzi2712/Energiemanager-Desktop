using Energy;
using System.IO;
using System.Runtime.InteropServices;

namespace SysDatIQ;

static class Installer
{
    // WINTRUST_FILE_INFO and WINTRUST_DATA, WTD_CHOICE_FILE with no interactive fallback.
    [StructLayout(LayoutKind.Sequential, CharSet=CharSet.Unicode)]
    struct FileInfo
    {
        public uint Size;
        public string Path;
        public IntPtr Handle,Subject;
    }
    [StructLayout(LayoutKind.Sequential)]
    struct TrustData
    {
        public uint Size;
        public IntPtr Policy,Client;
        public uint UI,Revocation,Choice;
        public IntPtr File;
        public uint State;
        public IntPtr StateData,Url;
        public uint Flags,Context;
        public IntPtr Settings;
    }
    [DllImport("wintrust.dll",ExactSpelling=true)]
    static extern int WinVerifyTrust(IntPtr window,ref Guid action,ref TrustData data);

    public static void Verify(string path,Release release)
    {
        var action=new Guid("00AAC56B-CD44-11D0-8CC2-00C04FC295EE");
        var info=new FileInfo{Size=(uint)Marshal.SizeOf<FileInfo>(),Path=path};
        var data=new TrustData{Size=(uint)Marshal.SizeOf<TrustData>(),UI=2,Revocation=1,Choice=1,
            File=Marshal.AllocHGlobal(Marshal.SizeOf<FileInfo>())};
        try
        {
            Marshal.StructureToPtr(info,data.File,false);
            if(WinVerifyTrust(new IntPtr(-1),ref action,ref data)!=0)
                throw new InvalidDataException("Windows konnte die Signatur des Updates nicht bestätigen.");
        }
        finally
        {
            Marshal.DestroyStructure<FileInfo>(data.File);
            Marshal.FreeHGlobal(data.File);
        }
        dynamic installer=Activator.CreateInstance(Type.GetTypeFromProgID("WindowsInstaller.Installer",true)!)!;
        dynamic database=installer.OpenDatabase(path,0);
        string Property(string key)
        {
            dynamic view=database.OpenView($"SELECT `Value` FROM `Property` WHERE `Property`='{key}'");
            view.Execute();
            return view.Fetch().StringData[1];
        }
        if(Guid.Parse(Property("UpgradeCode"))!=new Guid("5e944033-6213-4ba9-8dbb-c3275431ea47")
            || Property("ProductVersion")!=release.Version.ToString())
            throw new InvalidDataException("Update passt nicht zur Anwendung.");
    }
}
