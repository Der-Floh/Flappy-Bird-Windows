using System.Runtime.InteropServices;

namespace Flappy_Bird_Windows.Interop;

internal static class TaskbarSlot
{
    private const ushort VariantTypeString = 31;

    private static PropertyKey _appUserModelId = new(new Guid("9F4C2855-9F79-4B39-A8D0-E1D42DE1D5F3"), 5);

    public static void Assign(IntPtr window, string slot)
    {
        var text = Marshal.StringToCoTaskMemUni($"FlappyBirdWindows.{slot}");
        SetAppUserModelId(window, new PropVariant { Type = VariantTypeString, Value = text });
        Marshal.FreeCoTaskMem(text);
    }

    public static void Clear(IntPtr window) => SetAppUserModelId(window, default);

    private static void SetAppUserModelId(IntPtr window, PropVariant value)
    {
        var storeId = typeof(IPropertyStore).GUID;
        if (SHGetPropertyStoreForWindow(window, ref storeId, out var store) != 0)
            return;

        store.SetValue(ref _appUserModelId, ref value);
        Marshal.ReleaseComObject(store);
    }

    [DllImport("shell32.dll")]
    private static extern int SHGetPropertyStoreForWindow(IntPtr window, ref Guid interfaceId, out IPropertyStore store);

    [ComImport, Guid("886D8EEB-8CF2-4446-8D02-CDBA1DBDCF99"), InterfaceType(ComInterfaceType.InterfaceIsIUnknown)]
    private interface IPropertyStore
    {
        void GetCount(out uint count);

        void GetAt(uint index, out PropertyKey key);

        void GetValue(ref PropertyKey key, out PropVariant value);

        void SetValue(ref PropertyKey key, ref PropVariant value);

        void Commit();
    }

    [StructLayout(LayoutKind.Sequential, Pack = 4)]
    private readonly struct PropertyKey(Guid category, uint id)
    {
        private readonly Guid _category = category;
        private readonly uint _id = id;
    }

    [StructLayout(LayoutKind.Sequential)]
    private struct PropVariant
    {
        public ushort Type;
        private readonly ushort _reserved1;
        private readonly ushort _reserved2;
        private readonly ushort _reserved3;
        public IntPtr Value;
        private readonly IntPtr _padding;
    }
}
